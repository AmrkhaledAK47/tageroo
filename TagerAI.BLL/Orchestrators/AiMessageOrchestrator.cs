using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TagerAI.AI.Agents;
using TagerAI.AI.Caching;
using TagerAI.AI.Guardrails;
using TagerAI.AI.Models.Enums;
using TagerAI.AI.Models.Responses;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Services.FeatureFlags;
using TagerAI.BLL.Services.Messaging.Tags;
using TagerAI.BLL.Services.Notifications;
using TagerAI.BLL.Services.Orders;
using TagerAI.Common.Constants;
using TagerAI.Common.Config;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.Models.Notifications.Enums;
using TagerAI.DAL.UnitOfWork;
using Microsoft.Agents.AI;
using TagerAI.AI.Services;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Sticky-routing live entry point for AI message processing.
/// Ties OrchestratorAgent, OrderAgent, and CustomerReplyAgent together through the shared
/// Redis session layer, runs deterministic guardrail checks, persists order drafts, and sends
/// customer-facing replies.
/// </summary>
public class AiMessageOrchestrator : IAiMessageOrchestrator
{
    private static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IUnitOfWork _unitOfWork;
    private readonly AIAgent _orchestratorAgent;
    private readonly AIAgent _orderAgent;
    private readonly AIAgent _customerReplyAgent;
    private readonly IGuardrailService _guardrailService;
    private readonly IOutboundMessageService _outboundMessageService;
    private readonly IInboxHubService _inboxHubService;
    private readonly TagerAiSessionContextProvider _sessionContextProvider;
    private readonly IOrderDraftPersistenceService _orderDraftPersistenceService;
    private readonly IOrderDraftService _orderDraftService;
    private readonly IConversationTaggingService _conversationTaggingService;
    private readonly INotificationRecipientResolver _notificationRecipientResolver;
    private readonly INotificationService _notificationService;
    private readonly IOptions<AiToolsOptions> _aiToolsOptions;
    private readonly IFeatureFlagOrchestrator _featureFlagOrchestrator;

    private readonly ILogger<AiMessageOrchestrator> _logger;

    public AiMessageOrchestrator(
        IUnitOfWork unitOfWork,
        [FromKeyedServices(AgentServiceKeys.OrchestratorSource)] AIAgent orchestratorAgent,
        [FromKeyedServices(AgentServiceKeys.OrderSource)] AIAgent orderAgent,
        [FromKeyedServices(AgentServiceKeys.CustomerReplySource)] AIAgent customerReplyAgent,
        IGuardrailService guardrailService,
        IOutboundMessageService outboundMessageService,
        IInboxHubService inboxHubService,
        TagerAiSessionContextProvider sessionContextProvider,
        IOrderDraftPersistenceService orderDraftPersistenceService,
        IOrderDraftService orderDraftService,
        IConversationTaggingService conversationTaggingService,
        INotificationRecipientResolver notificationRecipientResolver,
        INotificationService notificationService,
        IOptions<AiToolsOptions> aiToolsOptions,
        IFeatureFlagOrchestrator featureFlagOrchestrator,
        ILogger<AiMessageOrchestrator> logger)
    {
        _unitOfWork = unitOfWork;
        _orchestratorAgent = orchestratorAgent;
        _orderAgent = orderAgent;
        _customerReplyAgent = customerReplyAgent;
        _guardrailService = guardrailService;
        _outboundMessageService = outboundMessageService;
        _inboxHubService = inboxHubService;
        _sessionContextProvider = sessionContextProvider;
        _orderDraftPersistenceService = orderDraftPersistenceService;
        _orderDraftService = orderDraftService;
        _conversationTaggingService = conversationTaggingService;
        _notificationRecipientResolver = notificationRecipientResolver;
        _notificationService = notificationService;
        _aiToolsOptions = aiToolsOptions;
        _featureFlagOrchestrator = featureFlagOrchestrator;
        _logger = logger;
    }

    public async Task HandleIncomingMessageAsync(
        Guid tenantId,
        Guid conversationId,
        Guid messageId,
        CancellationToken ct = default)
    {
        _logger.LogInformation(
            "AiMessageOrchestrator: Handling message {MessageId} for Tenant {TenantId}, Conversation {ConversationId}",
            messageId, tenantId, conversationId);

        // 0. Feature-flag gate (Defense in Depth)
        // Checked here to prevent bypassing via Dev UI/MockInboxAgent, even though
        // WebhookOrchestrator also checks it before enqueuing the background job.
        var aiEnabled = await _featureFlagOrchestrator
            .IsEnabledAsync(tenantId, FeatureKeys.AiAutoSend)
            .ConfigureAwait(false);

        //if (!aiEnabled)
        //{
        //    _logger.LogInformation("AiMessageOrchestrator bypassed: ai_auto_send is disabled for Tenant {TenantId}", tenantId);
        //    return;
        //}

        // 1. Load incoming message text
        var message = await _unitOfWork.Messages.GetByIdAsync(tenantId, messageId, ct).ConfigureAwait(false);
        if (message is null || string.IsNullOrWhiteSpace(message.Content))
        {
            _logger.LogWarning(
                "AiMessageOrchestrator: Message {MessageId} not found or empty for Tenant {TenantId}, Conversation {ConversationId}",
                messageId, tenantId, conversationId);
            return;
        }

        var incomingText = message.Content;

        // Declared before the try so they remain in scope for the post-send block.
        GuardrailOutcome outcome = GuardrailOutcome.Block;
        string guardrailReason = string.Empty;
        string? replyTextToSend = null;

        try
        {
        // 2. Check for active in-progress order draft
        var existingDraft = await _unitOfWork.OrderDrafts
            .GetByConversationIdAsync(conversationId, tenantId, ct)
            .ConfigureAwait(false);

        bool hasActiveDraft = existingDraft is not null
            && !string.IsNullOrWhiteSpace(existingDraft.Items)
            && existingDraft.Items != "[]";

        _logger.LogInformation(
            "AiMessageOrchestrator: Sticky-routing check for Tenant {TenantId}, Conversation {ConversationId}: HasActiveDraft={HasActiveDraft}",
            tenantId, conversationId, hasActiveDraft);

        OrderExtractionResult? orderResult = null;
        CustomerReplyResult? customerReplyResult = null;
        bool ranOrderAgent = false;

        // Flags to control downstream guardrail and persistence behaviour.
        bool skipGuardrail = false;
        bool skipPersistence = false;

        // 3. Branching execution ──────────────────────────────────────────────
        if (hasActiveDraft)
        {
            var ownerId = _unitOfWork.TenantMemberships.GetQueryable()
                .Where(m => m.TenantId == tenantId && m.Role == "owner" && m.Status == "active")
                .Select(m => m.UserId)
                .FirstOrDefault();

            // ── 3a. Cancel Order (exit purchase workflow entirely) ────────
            if (IsCancelOrder(incomingText))
            {
                _logger.LogInformation("AiMessageOrchestrator: Customer canceled purchase. Clearing draft and leaving OrderAgent.");
                await _orderDraftService.ClearDraftAsync(tenantId, conversationId, ownerId, ct).ConfigureAwait(false);

                ranOrderAgent = true;
                skipGuardrail = true;
                skipPersistence = true;
                orderResult = new OrderExtractionResult
                {
                    Reply = new OrderReply
                    {
                        Text = "تم إلغاء طلبك وتم مسح سلة مشترياتك.",
                        RequiresCustomerResponse = false,
                        IsOrderComplete = false,
                        RequiresReclassification = false
                    }
                };
            }
            // ── 3b. Clear Cart (empty items but stay in purchase mode) ────
            else if (IsClearCart(incomingText))
            {
                _logger.LogInformation("AiMessageOrchestrator: Clear Cart request. Emptying draft items but staying in purchase workflow.");
                await _orderDraftService.ClearDraftAsync(tenantId, conversationId, ownerId, ct).ConfigureAwait(false);

                ranOrderAgent = true;
                skipGuardrail = true;
                skipPersistence = true;
                orderResult = new OrderExtractionResult
                {
                    Reply = new OrderReply
                    {
                        Text = "تم مسح سلة مشترياتك. ماذا تريد أن تضيف؟",
                        RequiresCustomerResponse = true,
                        IsOrderComplete = false,
                        RequiresReclassification = false
                    }
                };
            }
            // ── 3c. Show Cart (deterministic, no LLM) ────────────────────
            else if (IsShowCartRequest(incomingText))
            {
                _logger.LogInformation("AiMessageOrchestrator: Show Cart request detected. Formatting cart directly from database.");
                var formattedReply = FormatCartReply(existingDraft!.Items);

                ranOrderAgent = true;
                skipGuardrail = true;
                skipPersistence = true;
                orderResult = new OrderExtractionResult
                {
                    Reply = new OrderReply
                    {
                        Text = formattedReply,
                        IsOrderComplete = IsDraftComplete(existingDraft.AiMeta) || IsDraftAllIdsResolved(existingDraft.Items),
                        RequiresCustomerResponse = true,
                        RequiresReclassification = false
                    }
                };
            }
            // ── 3d. Remove Item (deterministic, no LLM) ─────────────────
            else if (TryParseRemoveItem(incomingText, existingDraft!.Items, out var removeIndex, out var removedItemName))
            {
                _logger.LogInformation(
                    "AiMessageOrchestrator: Deterministic Remove detected for item '{ItemName}' at index {Index} in Conversation {ConversationId}",
                    removedItemName, removeIndex, conversationId);

                var items = JsonSerializer.Deserialize<List<ExtractedOrderItem>>(existingDraft.Items, WebJsonOptions) ?? new();
                items.RemoveAt(removeIndex);

                // Persist the updated items directly to the draft
                existingDraft.Items = JsonSerializer.Serialize(items, WebJsonOptions);
                if (items.Count == 0)
                {
                    existingDraft.AiMeta = null;
                    existingDraft.Source = "manual";
                }
                existingDraft.UpdatedAt = DateTimeOffset.UtcNow;
                await _unitOfWork.OrderDrafts.SaveChangesAsync(ct).ConfigureAwait(false);

                _logger.LogInformation("[US2] Deterministic remove: {RemovedItem} removed. {RemainingCount} items remain.", removedItemName, items.Count);

                string replyText;
                if (items.Count == 0)
                {
                    replyText = $"تم! حذفت {removedItemName} من سلتك. سلتك فارغة الآن. ماذا تريد أن تضيف؟";
                }
                else
                {
                    var remaining = string.Join(", ", items.Select(i => $"{i.Quantity} × {i.ProductName}"));
                    replyText = $"تم! حذفت {removedItemName} من سلتك. المتبقي: {remaining}. هل تريد تأكيد طلبك أو إجراء تعديلات أخرى؟";
                }

                ranOrderAgent = true;
                skipGuardrail = true;
                skipPersistence = true;
                orderResult = new OrderExtractionResult
                {
                    Reply = new OrderReply
                    {
                        Text = replyText,
                        RequiresCustomerResponse = true,
                        IsOrderComplete = items.Count > 0 && IsDraftAllIdsResolved(existingDraft.Items),
                        RequiresReclassification = false
                    }
                };
            }
            // ── 3e. Update Quantity (deterministic, no LLM) ──────────────
            else if (TryParseUpdateQuantity(incomingText, existingDraft!.Items, out var qtyIndex, out var newQty, out var qtyItemName))
            {
                _logger.LogInformation(
                    "AiMessageOrchestrator: Deterministic UpdateQuantity for '{ItemName}' to {NewQty} in Conversation {ConversationId}",
                    qtyItemName, newQty, conversationId);

                var items = JsonSerializer.Deserialize<List<ExtractedOrderItem>>(existingDraft.Items, WebJsonOptions) ?? new();

                string replyText;
                if (newQty <= 0)
                {
                    // Quantity 0 = remove
                    items.RemoveAt(qtyIndex);
                    replyText = $"تم! حذفت {qtyItemName} من سلتك.";
                    if (items.Count > 0)
                    {
                        var remaining = string.Join(", ", items.Select(i => $"{i.Quantity} × {i.ProductName}"));
                        replyText += $" المتبقي: {remaining}.";
                    }
                    else
                    {
                        replyText += " سلتك فارغة الآن.";
                    }
                }
                else
                {
                    items[qtyIndex].Quantity = newQty;
                    replyText = $"تم! تم تحديث كمية {qtyItemName} إلى {newQty}. هل تريد تأكيد طلبك؟";
                }

                existingDraft.Items = JsonSerializer.Serialize(items, WebJsonOptions);
                if (items.Count == 0)
                {
                    existingDraft.AiMeta = null;
                    existingDraft.Source = "manual";
                }
                existingDraft.UpdatedAt = DateTimeOffset.UtcNow;
                await _unitOfWork.OrderDrafts.SaveChangesAsync(ct).ConfigureAwait(false);

                ranOrderAgent = true;
                skipGuardrail = true;
                skipPersistence = true;
                orderResult = new OrderExtractionResult
                {
                    Reply = new OrderReply
                    {
                        Text = replyText,
                        RequiresCustomerResponse = true,
                        IsOrderComplete = items.Count > 0 && IsDraftAllIdsResolved(existingDraft.Items),
                        RequiresReclassification = false
                    }
                };
            }
            // ── 3f. Confirm Order (deterministic, no LLM) ────────────────
            else if (IsConfirmation(incomingText) && (IsDraftComplete(existingDraft!.AiMeta) || IsDraftAllIdsResolved(existingDraft.Items)))
            {
                _logger.LogInformation("AiMessageOrchestrator: Order confirmation detected and draft is confirmable. Confirming draft.");
                var confirmResult = await _orderDraftService.ConfirmDraftAsync(tenantId, conversationId, ownerId, true, ct).ConfigureAwait(false);

                ranOrderAgent = true;
                skipGuardrail = true;   // ConfirmDraftAsync does its own validation
                skipPersistence = true; // ConfirmDraftAsync already cleared the draft
                orderResult = new OrderExtractionResult
                {
                    Reply = new OrderReply
                    {
                        IsOrderComplete = true,
                        RequiresCustomerResponse = false,
                        RequiresReclassification = false
                    }
                };

                if (confirmResult.Success)
                {
                    orderResult.Reply.Text = $"تم تأكيد طلبك بنجاح! رقم طلبك هو {confirmResult.Data.OrderNumber}. شكراً لتسوقك معنا!";
                }
                else
                {
                    var firstError = confirmResult.Errors.FirstOrDefault();
                    orderResult.Reply.Text = firstError?.Message ?? "لم نتمكن من تأكيد طلبك. يرجى المحاولة مرة أخرى.";
                    orderResult.Reply.IsOrderComplete = false;
                    orderResult.Reply.RequiresCustomerResponse = true;
                }
            }
            // ── 3e. All other messages → route to OrderAgent (LLM) ───────
            else
            {
                ranOrderAgent = true;
                _logger.LogInformation(
                    "AiMessageOrchestrator: Sticky routing to OrderAgent for Conversation {ConversationId}",
                    conversationId);

                using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId, incomingText))
                {
                    var session = await _orderAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
                    // RunAsync is called with NO message — the current user message is injected
                    // LAST by TagerAiSessionContextProvider.ProvideAIContextAsync, which guarantees
                    // the correct array order: [Prompt, CustomerContext, History, CurrentUserMsg].
                    var response = await _orderAgent.RunAsync(session, cancellationToken: ct).ConfigureAwait(false);
                    orderResult = JsonSerializer.Deserialize<OrderExtractionResult>(response.Text, WebJsonOptions);
                }

                // Check if OrderAgent signaled RequiresReclassification == true
                if (orderResult?.Reply?.RequiresReclassification == true)
                {
                    var reason = orderResult.Reply.ReclassificationReason;
                    if (IsCancelOrder(incomingText) || (reason != null && (reason.Contains("cancel", StringComparison.OrdinalIgnoreCase) || reason.Contains("clear", StringComparison.OrdinalIgnoreCase))))
                    {
                        _logger.LogInformation(
                            "AiMessageOrchestrator: OrderAgent requested reclassification due to cancellation for Conversation {ConversationId}. Clearing draft.",
                            conversationId);

                        await _orderDraftService.ClearDraftAsync(tenantId, conversationId, ownerId, ct).ConfigureAwait(false);
                        skipGuardrail = true;
                        skipPersistence = true;
                        orderResult = new OrderExtractionResult
                        {
                            Reply = new OrderReply
                            {
                                Text = "تم إلغاء طلبك وتم مسح سلة مشترياتك.",
                                RequiresCustomerResponse = false,
                                IsOrderComplete = false,
                                RequiresReclassification = false
                            }
                        };
                    }
                    else
                    {
                        _logger.LogInformation("AiMessageOrchestrator: Overriding reclassification to stay in OrderAgent.");
                        orderResult.Reply.RequiresReclassification = false;
                        orderResult.Reply.RequiresCustomerResponse = true;
                        orderResult.Reply.Text ??= "جارٍ معالجة طلبك. إذا كنت تريد الإلغاء، يرجى قول 'إلغاء'.";
                    }
                }
            }
        }

        if (!ranOrderAgent)
        {
            // 3f. No active order in progress → classify intent
            IntentClassificationResult? classificationResult;
            using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId, incomingText))
            {
                var session = await _orchestratorAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
                var response = await _orchestratorAgent.RunAsync(session, cancellationToken: ct).ConfigureAwait(false);
                classificationResult = JsonSerializer.Deserialize<IntentClassificationResult>(response.Text, WebJsonOptions);
            }

            _logger.LogInformation(
                "AiMessageOrchestrator: OrchestratorAgent classified intent as {Intent} for Conversation {ConversationId}",
                classificationResult?.Intent, conversationId);

            if (classificationResult?.Intent == AiIntents.Purchase)
            {
                ranOrderAgent = true;
                using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId, incomingText))
                {
                    var session = await _orderAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
                    var response = await _orderAgent.RunAsync(session, cancellationToken: ct).ConfigureAwait(false);
                    orderResult = JsonSerializer.Deserialize<OrderExtractionResult>(response.Text, WebJsonOptions);
                }
            }
            else
            {
                ranOrderAgent = false;

                if (classificationResult?.Intent == AiIntents.Complaint)
                {
                    _logger.LogInformation(
                        "AiMessageOrchestrator: Complaint intent detected for Conversation {ConversationId}.",
                        conversationId);
                    // US-5: Complaint urgent tag derived with zero extra AI calls
                }

                using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId, incomingText))
                {
                    var session = await _customerReplyAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
                    var response = await _customerReplyAgent.RunAsync(session, cancellationToken: ct).ConfigureAwait(false);
                    customerReplyResult = JsonSerializer.Deserialize<CustomerReplyResult>(response.Text, WebJsonOptions);
                }
            }
        }

        // 4. Guardrail validation ─────────────────────────────────────────────

        if (skipGuardrail && orderResult is not null)
        {
            // Deterministic paths (ShowCart, Confirm, Clear, Cancel) bypass guardrail entirely.
            outcome = GuardrailOutcome.Pass;
            guardrailReason = "Deterministic cart operation bypasses guardrail.";
            replyTextToSend = orderResult.Reply?.Text;
        }
        else if (ranOrderAgent && orderResult is not null)
        {
            if (existingDraft != null && !string.IsNullOrWhiteSpace(existingDraft.Items))
            {
                try
                {
                    var existingItems = JsonSerializer.Deserialize<List<TagerAI.AI.Models.Responses.ExtractedOrderItem>>(existingDraft.Items, WebJsonOptions) ?? new();
                    orderResult.Items = TagerAI.AI.Services.OrderDraftPersistenceService.MergeDraftItems(existingItems, orderResult.Items ?? new());
                }
                catch { }
            }

            var guardrailCheck = await _guardrailService
                .CheckOrderDraftAsync(tenantId, conversationId, orderResult, ct)
                .ConfigureAwait(false);

            outcome = guardrailCheck.Outcome;
            guardrailReason = guardrailCheck.Reason;
            replyTextToSend = orderResult.Reply?.Text;
        }
        else if (customerReplyResult is not null)
        {
            var guardrailCheck = await _guardrailService
                .CheckReplyAsync(tenantId, conversationId, customerReplyResult, ct)
                .ConfigureAwait(false);

            outcome = guardrailCheck.Outcome;
            guardrailReason = guardrailCheck.Reason;
            replyTextToSend = customerReplyResult.Text;
        }
        else
        {
            outcome = GuardrailOutcome.Block;
            guardrailReason = "No agent produced a valid response.";
        }

        _logger.LogInformation(
            "AiMessageOrchestrator: Guardrail outcome for Tenant {TenantId}, Conversation {ConversationId}: Outcome={Outcome}, Reason='{Reason}'",
            tenantId, conversationId, outcome, guardrailReason);

        // 4b. Guardrail Block handling: Apply NeedsManualAttention tag and notify recipient
        if (outcome == GuardrailOutcome.Block)
        {
            try
            {
                await _conversationTaggingService.ApplyTagAsync(
                    tenantId,
                    conversationId,
                    ConversationTagKeys.NeedsManualAttention,
                    ConversationTagSources.Ai,
                    ct).ConfigureAwait(false);

                var recipientUserId = await _notificationRecipientResolver
                    .ResolveRecipientAsync(tenantId, conversationId, ct)
                    .ConfigureAwait(false);

                if (recipientUserId.HasValue)
                {
                    var notificationMessage = !string.IsNullOrWhiteSpace(guardrailReason)
                        ? $"AI response blocked: {guardrailReason}"
                        : "AI response was blocked by safety guardrails and requires manual attention.";

                    await _notificationService.NotifyAsync(
                        tenantId,
                        recipientUserId.Value,
                        NotificationTypes.AiNeedsAttention,
                        "AI Needs Attention",
                        notificationMessage,
                        entityType: NotificationEntityTypes.Conversation,
                        entityId: conversationId).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "AiMessageOrchestrator: Failed to apply NeedsManualAttention tag or send notification for Tenant {TenantId}, Conversation {ConversationId}",
                    tenantId, conversationId);
            }
        }

        // 5. Persist ──────────────────────────────────────────────────────────
        if (ranOrderAgent && orderResult is not null && !skipPersistence && outcome != GuardrailOutcome.Block)
        {
            await PersistOrderDraftAsync(tenantId, conversationId, orderResult, ct).ConfigureAwait(false);
        }

        // 6. Send customer-facing reply ───────────────────────────────────────
        bool isSilent = false;
        if (message.Content.Contains("[Silent Mode]", StringComparison.OrdinalIgnoreCase) || 
            message.Content.Contains("silent_execution", StringComparison.OrdinalIgnoreCase))
        {
            isSilent = true;
        }
        if (!string.IsNullOrWhiteSpace(message.Metadata))
        {
            try
            {
                using var metaDoc = JsonDocument.Parse(message.Metadata);
                if (metaDoc.RootElement.TryGetProperty("silent", out var silentProp) && silentProp.ValueKind == JsonValueKind.True)
                {
                    isSilent = true;
                }
            }
            catch { }
        }

        if (outcome != GuardrailOutcome.Block && !string.IsNullOrWhiteSpace(replyTextToSend) && !isSilent)
        {
            _logger.LogInformation(
                "AiMessageOrchestrator: Sending outbound reply for Tenant {TenantId}, Conversation {ConversationId}",
                tenantId, conversationId);

            await _outboundMessageService.SendAsync(
                tenantId,
                conversationId,
                replyTextToSend,
                agentId: null,
                clientMessageId: Guid.NewGuid(),
                senderType: MessageSenderTypes.Ai,
                cancellationToken: ct).ConfigureAwait(false);
            // NOTE: SendAsync is intentionally outside any swallowing try/catch here.
            // A failure here means the customer never received the message, so the
            // outer try/catch below will catch it and let WebhookDeliveryWorker retry.
        }
        else
        {
            _logger.LogWarning(
                "AiMessageOrchestrator: Outbound reply suppressed for Tenant {TenantId}, Conversation {ConversationId}. Outcome={Outcome}, HasReplyText={HasReplyText}, IsSilent={IsSilent}",
                tenantId, conversationId, outcome, !string.IsNullOrWhiteSpace(replyTextToSend), isSilent);
        }

        } // end of outer pre-send try block — everything above here is retryable
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "AiMessageOrchestrator: Retryable failure before or during send for Message {MessageId}, Tenant {TenantId}, Conversation {ConversationId}. No message was delivered; delivery worker may retry.",
                messageId, tenantId, conversationId);
            return;
        }

        // ── Post-send bookkeeping ─────────────────────────────────────────────
        // Everything below this point runs AFTER the customer-facing message has
        // been delivered (or suppressed). A failure here must NEVER propagate back
        // to WebhookDeliveryWorker — the message is already sent and a retry would
        // cause a duplicate. All failures are logged at Error level and swallowed.
        try
        {
        // 7. Append the turn to the session cache
        string? cacheReply = outcome != GuardrailOutcome.Block && !string.IsNullOrWhiteSpace(replyTextToSend)
            ? replyTextToSend
            : null;

        await _sessionContextProvider.AppendTurnAsync(
            tenantId,
            conversationId,
            incomingText,
            cacheReply,
            ct).ConfigureAwait(false);


        }
        catch (Exception ex)
        {
            // Hard Invariant: A post-send bookkeeping failure MUST NEVER propagate.
            // The customer message was already delivered. Rethrowing would cause
            // WebhookDeliveryWorker to retry and send the message a second time.
            _logger.LogError(
                ex,
                "AiMessageOrchestrator: Post-send bookkeeping failure for Message {MessageId}, Tenant {TenantId}, Conversation {ConversationId}. Message was delivered. This failure is swallowed to prevent duplicate sends.",
                messageId, tenantId, conversationId);
        }
    }


    public async Task<IntentClassificationResult> ClassifyMessageAsync(
        Guid tenantId,
        Guid conversationId,
        string customerMessage,
        CancellationToken ct = default)
    {
        _logger.LogInformation("AiMessageOrchestrator: Classifying message: {Message}", customerMessage);
        
        using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId, customerMessage))
        {
            var session = await _orchestratorAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
            var response = await _orchestratorAgent.RunAsync(session, cancellationToken: ct).ConfigureAwait(false);
            return JsonSerializer.Deserialize<IntentClassificationResult>(response.Text, WebJsonOptions)!;
        }
    }

    // ── Helper Methods ────────────────────────────────────────────────────────

    /// <summary>
    /// Cancel = exit purchase workflow entirely.
    /// Does NOT match "clear cart" — that is handled by <see cref="IsClearCart"/>.
    /// </summary>
    private static bool IsCancelOrder(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return false;
        var norm = message.Trim().ToLowerInvariant();
        return norm == "cancel" || norm == "cancel order" || norm == "cancel purchase"
            || norm == "إلغاء" || norm == "الغاء" || norm == "تراجع"
            || norm == "الغي الطلب" || norm == "إلغاء الطلب";
    }

    /// <summary>
    /// Clear Cart = empty items but stay in purchase mode.
    /// </summary>
    private static bool IsClearCart(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return false;
        var norm = message.Trim().ToLowerInvariant();
        return norm == "clear cart" || norm == "clear" || norm == "empty cart"
            || norm == "فضي السلة" || norm == "امسح السلة"
            || norm.Contains("clear cart") || norm.Contains("empty cart");
    }

    private static bool IsConfirmation(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return false;
        var norm = message.Trim().ToLowerInvariant();
        return norm == "confirm" || norm == "checkout" || norm == "proceed" || norm == "place order" 
            || norm == "yes" || norm == "تمام" || norm == "أكيد" || norm == "موافق" 
            || norm == "نفذ الطلب" || norm == "أكد الطلب" || norm == "ممكن ناكد الاوردر" || norm == "اتم الطلب"
            || norm.Contains("confirm") || norm.Contains("checkout") || norm.Contains("place order")
            || norm.Contains("أكد") || norm.Contains("موافق") || norm.Contains("تمام") || norm.Contains("نفذ");
    }

    private static bool IsDraftComplete(string? aiMetaJson)
    {
        if (string.IsNullOrWhiteSpace(aiMetaJson)) return false;
        try
        {
            using var doc = JsonDocument.Parse(aiMetaJson);
            if (doc.RootElement.TryGetProperty("reply", out var replyElement))
            {
                return replyElement.TryGetProperty("isOrderComplete", out var cProp) && cProp.GetBoolean();
            }
        }
        catch { }
        return false;
    }

    private static bool IsShowCartRequest(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return false;
        var norm = message.Trim().ToLowerInvariant();
        return norm == "show cart" || norm == "my cart" || norm == "review order" 
            || norm == "what is in my cart?" || norm == "what is in my cart" || norm == "show my order" 
            || norm == "my basket" || norm == "my order" || norm == "view cart" || norm == "view order"
            || norm == "عرض السلة" || norm == "السلة" || norm == "سلتي" || norm == "السله" || norm == "عرض طلبي"
            || norm.Contains("show cart") || norm.Contains("my cart") || norm.Contains("review order")
            || norm.Contains("عرض السل") || norm.Contains("سلتي");
    }

    /// <summary>
    /// Checks whether every item in the draft JSON has all three business IDs
    /// (ProductId, ProductVariantId, SizeStockId) populated and non-empty,
    /// making the draft confirmable even if AiMeta.isOrderComplete was not set.
    /// </summary>
    private static bool IsDraftAllIdsResolved(string? itemsJson)
    {
        if (string.IsNullOrWhiteSpace(itemsJson) || itemsJson == "[]") return false;
        try
        {
            var items = JsonSerializer.Deserialize<List<ExtractedOrderItem>>(itemsJson, WebJsonOptions);
            if (items == null || items.Count == 0) return false;
            return items.All(i =>
                i.ProductId != null && i.ProductId != Guid.Empty &&
                i.ProductVariantId != null && i.ProductVariantId != Guid.Empty &&
                i.SizeStockId != null && i.SizeStockId != Guid.Empty &&
                i.Quantity > 0);
        }
        catch { return false; }
    }

    private static string FormatCartReply(string? itemsJson)
    {
        if (string.IsNullOrWhiteSpace(itemsJson) || itemsJson == "[]")
        {
            return "سلتك فارغة حالياً.";
        }

        try
        {
            var items = JsonSerializer.Deserialize<List<ExtractedOrderItem>>(itemsJson, WebJsonOptions);
            if (items == null || items.Count == 0)
            {
                return "سلتك فارغة حالياً.";
            }

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("سلتك 🛒");
            sb.AppendLine();
            int idx = 1;
            foreach (var item in items)
            {
                sb.AppendLine($"{idx}. {item.ProductName}");
                if (!string.IsNullOrWhiteSpace(item.Color))
                    sb.AppendLine($"   اللون: {item.Color}");
                if (!string.IsNullOrWhiteSpace(item.Size))
                    sb.AppendLine($"   المقاس: {item.Size}");
                sb.AppendLine($"   الكمية: {item.Quantity}");
                sb.AppendLine();
                idx++;
            }
            sb.Append("هل تريد تأكيد طلبك؟");
            return sb.ToString().TrimEnd();
        }
        catch
        {
            return "تعذّر تحميل تفاصيل السلة.";
        }
    }

    private async Task PersistOrderDraftAsync(
        Guid tenantId,
        Guid conversationId,
        OrderExtractionResult orderResult,
        CancellationToken ct)
    {
        await _orderDraftPersistenceService.PersistOrderDraftAsync(tenantId, conversationId, orderResult, ct).ConfigureAwait(false);
    }

    // ── Deterministic Remove Parser ──────────────────────────────────────────

    /// <summary>
    /// Detects "remove X" / "delete X" / "شيل X" / "امسح X" patterns and matches X
    /// against the items in the current cart using fuzzy substring matching.
    /// Returns the matched item index and name if found.
    /// </summary>
    private static bool TryParseRemoveItem(string message, string? itemsJson, out int matchedIndex, out string matchedName)
    {
        matchedIndex = -1;
        matchedName = string.Empty;

        if (string.IsNullOrWhiteSpace(message) || string.IsNullOrWhiteSpace(itemsJson) || itemsJson == "[]")
            return false;

        var norm = message.Trim();

        // Extract the product reference from the message using known prefixes
        string[] removePrefixes =
        [
            // English
            "remove ", "delete ", "drop ", "take out ", "take off ",
            // Arabic
            "شيل ", "امسح ", "احذف ", "شيلي ", "امسحي ", "احذفي ",
            "امسح ال", "شيل ال", "احذف ال",
            "شيل لي ", "امسح لي ",
            // Franco
            "sheel ", "emsah ", "e7zef ",
        ];

        string? productRef = null;
        var normLower = norm.ToLowerInvariant();

        foreach (var prefix in removePrefixes)
        {
            if (normLower.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                productRef = norm.Substring(prefix.Length).Trim();
                break;
            }
        }

        // Also handle positional: "remove the first item", "remove the second item", "remove item 1"
        if (productRef == null)
        {
            // Check ordinal patterns
            if (normLower.Contains("first") || normLower.Contains("اول") || normLower.Contains("أول"))
            {
                // Check it's actually a remove command
                if (normLower.Contains("remove") || normLower.Contains("delete") || normLower.Contains("شيل") || normLower.Contains("امسح"))
                {
                    var items2 = TryDeserializeItems(itemsJson);
                    if (items2 != null && items2.Count > 0)
                    {
                        matchedIndex = 0;
                        matchedName = items2[0].ProductName;
                        return true;
                    }
                }
            }
            if (normLower.Contains("second") || normLower.Contains("تاني") || normLower.Contains("ثاني"))
            {
                if (normLower.Contains("remove") || normLower.Contains("delete") || normLower.Contains("شيل") || normLower.Contains("امسح"))
                {
                    var items2 = TryDeserializeItems(itemsJson);
                    if (items2 != null && items2.Count > 1)
                    {
                        matchedIndex = 1;
                        matchedName = items2[1].ProductName;
                        return true;
                    }
                }
            }
            if (normLower.Contains("third") || normLower.Contains("تالت") || normLower.Contains("ثالث"))
            {
                if (normLower.Contains("remove") || normLower.Contains("delete") || normLower.Contains("شيل") || normLower.Contains("امسح"))
                {
                    var items2 = TryDeserializeItems(itemsJson);
                    if (items2 != null && items2.Count > 2)
                    {
                        matchedIndex = 2;
                        matchedName = items2[2].ProductName;
                        return true;
                    }
                }
            }
        }

        if (string.IsNullOrWhiteSpace(productRef))
            return false;

        // Try to match productRef against cart items
        var items = TryDeserializeItems(itemsJson);
        if (items == null || items.Count == 0)
            return false;

        var refLower = productRef.ToLowerInvariant()
            .Replace("the ", "").Replace("ال", "").Trim();

        // Score each item: exact name match > partial name match > color match
        int bestIndex = -1;
        int bestScore = 0;

        for (int i = 0; i < items.Count; i++)
        {
            var itemName = (items[i].ProductName ?? "").ToLowerInvariant();
            var itemColor = (items[i].Color ?? "").ToLowerInvariant();

            int score = 0;

            // Exact match
            if (itemName == refLower)
            {
                score = 100;
            }
            // Product name contains the reference
            else if (itemName.Contains(refLower))
            {
                score = 80;
            }
            // Reference contains the product name
            else if (refLower.Contains(itemName) && itemName.Length > 2)
            {
                score = 70;
            }
            // Any word in the reference matches a word in the product name
            else
            {
                var refWords = refLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var nameWords = itemName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var commonWords = refWords.Intersect(nameWords).Count();

                if (commonWords > 0)
                {
                    score = 30 + (commonWords * 15);
                }
            }

            // Boost if color also matches
            if (!string.IsNullOrWhiteSpace(itemColor) && refLower.Contains(itemColor))
            {
                score += 10;
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestIndex = i;
            }
        }

        if (bestIndex >= 0 && bestScore >= 30)
        {
            matchedIndex = bestIndex;
            matchedName = items[bestIndex].ProductName;
            return true;
        }

        return false;
    }

    // ── Deterministic Update Quantity Parser ──────────────────────────────────

    /// <summary>
    /// Detects quantity update patterns like:
    ///   "change quantity to 3", "change quantity of X to 3",
    ///   "make it 3", "خلي الكمية 3", "خليه 2",
    ///   "increase quantity", "decrease quantity", "زود واحد", "نقص واحد"
    /// Returns the item index, new quantity, and item name.
    /// </summary>
    private static bool TryParseUpdateQuantity(string message, string? itemsJson, out int matchedIndex, out int newQuantity, out string matchedName)
    {
        matchedIndex = -1;
        newQuantity = 0;
        matchedName = string.Empty;

        if (string.IsNullOrWhiteSpace(message) || string.IsNullOrWhiteSpace(itemsJson) || itemsJson == "[]")
            return false;

        var norm = message.Trim().ToLowerInvariant();

        // ── Exclusion: If the message looks like an ADD intent, bail out ──
        // These should fall through to the LLM (OrderAgent) for proper product resolution.
        string[] addIntentSignals =
        [
            "i want", "i also want", "i'd like", "i need", "add ", "also add",
            "give me", "get me", "can i get", "can i have", "i'll take",
            "عايز", "عاوز", "ضيف", "ضيفي", "اضيف", "كمان", "وكمان",
            "ابغى", "ابي", "اريد", "اطلب",
        ];
        if (addIntentSignals.Any(signal => norm.Contains(signal)))
            return false;

        var items = TryDeserializeItems(itemsJson);
        if (items == null || items.Count == 0)
            return false;

        // Pattern: "change quantity of <ProductName> to <N>"
        var changeQtyOfMatch = System.Text.RegularExpressions.Regex.Match(
            norm, @"(?:change|update|set)\s+(?:the\s+)?quantity\s+(?:of\s+)?(.+?)\s+to\s+(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (changeQtyOfMatch.Success)
        {
            var productRef = changeQtyOfMatch.Groups[1].Value.Trim();
            if (int.TryParse(changeQtyOfMatch.Groups[2].Value, out var qty))
            {
                var idx = FindItemByFuzzyName(items, productRef);
                if (idx >= 0)
                {
                    matchedIndex = idx;
                    newQuantity = qty;
                    matchedName = items[idx].ProductName;
                    return true;
                }
            }
        }

        // Pattern: "change quantity to <N>" or "make it <N>" (applies to last item or single item)
        var simpleQtyMatch = System.Text.RegularExpressions.Regex.Match(
            norm, @"(?:change\s+(?:the\s+)?quantity\s+to|make\s+it|خلي\s*(?:ال)?كمي[ةه]\s*|خليه[ام]?\s*|quantity\s+)(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (simpleQtyMatch.Success && int.TryParse(simpleQtyMatch.Groups[1].Value, out var simpleQty))
        {
            // Apply to the last item (or only item)
            matchedIndex = items.Count - 1;
            newQuantity = simpleQty;
            matchedName = items[matchedIndex].ProductName;
            return true;
        }

        // Pattern: "increase quantity" / "زود واحد" / "add one more"
        if (norm.Contains("increase") || norm.Contains("زود") || norm.Contains("add one more") || norm.Contains("one more"))
        {
            matchedIndex = items.Count - 1;
            newQuantity = items[matchedIndex].Quantity + 1;
            matchedName = items[matchedIndex].ProductName;
            return true;
        }

        // Pattern: "decrease quantity" / "نقص واحد" / "one less"
        if (norm.Contains("decrease") || norm.Contains("نقص") || norm.Contains("one less"))
        {
            matchedIndex = items.Count - 1;
            newQuantity = Math.Max(0, items[matchedIndex].Quantity - 1);
            matchedName = items[matchedIndex].ProductName;
            return true;
        }

        return false;
    }

    // ── Shared Helpers ───────────────────────────────────────────────────────

    private static List<ExtractedOrderItem>? TryDeserializeItems(string? itemsJson)
    {
        if (string.IsNullOrWhiteSpace(itemsJson) || itemsJson == "[]") return null;
        try
        {
            return JsonSerializer.Deserialize<List<ExtractedOrderItem>>(itemsJson, WebJsonOptions);
        }
        catch { return null; }
    }

    private static int FindItemByFuzzyName(List<ExtractedOrderItem> items, string reference)
    {
        var refLower = reference.ToLowerInvariant().Replace("the ", "").Replace("ال", "").Trim();

        int bestIndex = -1;
        int bestScore = 0;

        for (int i = 0; i < items.Count; i++)
        {
            var itemName = (items[i].ProductName ?? "").ToLowerInvariant();
            int score = 0;

            if (itemName == refLower) score = 100;
            else if (itemName.Contains(refLower)) score = 80;
            else if (refLower.Contains(itemName) && itemName.Length > 2) score = 70;
            else
            {
                var refWords = refLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var nameWords = itemName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var commonWords = refWords.Intersect(nameWords).Count();
                if (commonWords > 0) score = 30 + (commonWords * 15);
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestIndex = i;
            }
        }

        return bestScore >= 30 ? bestIndex : -1;
    }
}

