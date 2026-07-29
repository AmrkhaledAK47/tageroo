using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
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
using TagerAI.BLL.Services.Orders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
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

        try
        {
        // 2. Check for active in-progress order draft
        var existingDraft = await _unitOfWork.OrderDrafts
            .GetByConversationIdAsync(conversationId, tenantId, ct)
            .ConfigureAwait(false);

        bool isOrderInProgress = false;
        if (existingDraft is not null && !string.IsNullOrWhiteSpace(existingDraft.Items) && existingDraft.Items != "[]")
        {
            isOrderInProgress = true;
        }

        _logger.LogInformation(
            "AiMessageOrchestrator: Sticky-routing check for Tenant {TenantId}, Conversation {ConversationId}: IsOrderInProgress={IsOrderInProgress}",
            tenantId, conversationId, isOrderInProgress);

        OrderExtractionResult? orderResult = null;
        CustomerReplyResult? customerReplyResult = null;
        bool ranOrderAgent = false;

        // 3. Branching execution
        if (isOrderInProgress)
        {
            var ownerId = _unitOfWork.TenantMemberships.GetQueryable()
                .Where(m => m.TenantId == tenantId && m.Role == "owner" && m.Status == "active")
                .Select(m => m.UserId)
                .FirstOrDefault();

            if (IsCancellation(incomingText))
            {
                _logger.LogInformation("AiMessageOrchestrator: Customer canceled purchase. Clearing draft and leaving OrderAgent.");
                await _orderDraftService.ClearDraftAsync(tenantId, conversationId, ownerId, ct).ConfigureAwait(false);
                isOrderInProgress = false;
            }
            else if (IsDraftComplete(existingDraft!.AiMeta) && IsConfirmation(incomingText))
            {
                _logger.LogInformation("AiMessageOrchestrator: Order confirmation detected and draft is complete. Confirming draft.");
                var confirmResult = await _orderDraftService.ConfirmDraftAsync(tenantId, conversationId, ownerId, ct).ConfigureAwait(false);
                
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
                    orderResult.Reply.Text = $"Order created successfully. Order Number {confirmResult.Data.OrderNumber}";
                }
                else
                {
                    var firstError = confirmResult.Errors.FirstOrDefault();
                    orderResult.Reply.Text = firstError?.Message ?? "Could not confirm order.";
                }

                ranOrderAgent = true;
            }
            else
            {
                // Active order in progress -> route directly to OrderAgent
                ranOrderAgent = true;
                _logger.LogInformation(
                    "AiMessageOrchestrator: Sticky routing to OrderAgent for Conversation {ConversationId}",
                    conversationId);

                using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId))
                {
                    var session = await _orderAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
                    var response = await _orderAgent.RunAsync(incomingText, session, cancellationToken: ct).ConfigureAwait(false);
                    orderResult = JsonSerializer.Deserialize<OrderExtractionResult>(response.Text, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                }

                // Check if OrderAgent signaled RequiresReclassification == true
                if (orderResult!.Reply?.RequiresReclassification == true)
                {
                    var reason = orderResult.Reply.ReclassificationReason;
                    if (IsCancellation(incomingText) || (reason != null && (reason.Contains("cancel") || reason.Contains("clear"))))
                    {
                        _logger.LogInformation(
                            "AiMessageOrchestrator: OrderAgent requested reclassification due to cancellation for Conversation {ConversationId}. Clearing draft.",
                            conversationId);

                        await _orderDraftService.ClearDraftAsync(tenantId, conversationId, ownerId, ct).ConfigureAwait(false);
                        ranOrderAgent = false;
                        orderResult = null;
                    }
                    else
                    {
                        _logger.LogInformation("AiMessageOrchestrator: Overriding reclassification to stay in OrderAgent.");
                        orderResult.Reply.RequiresReclassification = false;
                        orderResult.Reply.RequiresCustomerResponse = true;
                        orderResult.Reply.Text = "We are currently setting up your order. If you would like to cancel your request, please say cancel.";
                    }
                }
            }
        }

        if (!ranOrderAgent)
        {
            // 3b. No active order in progress (or reclassification requested) -> classify intent
            IntentClassificationResult? classificationResult;
            using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId))
            {
                var session = await _orchestratorAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
                var response = await _orchestratorAgent.RunAsync(incomingText, session, cancellationToken: ct).ConfigureAwait(false);
                classificationResult = JsonSerializer.Deserialize<IntentClassificationResult>(response.Text, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            }

            _logger.LogInformation(
                "AiMessageOrchestrator: OrchestratorAgent classified intent as {Intent} for Conversation {ConversationId}",
                classificationResult?.Intent, conversationId);

            if (classificationResult?.Intent == AiIntents.Purchase)
            {
                ranOrderAgent = true;
                using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId))
                {
                    var session = await _orderAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
                    var response = await _orderAgent.RunAsync(incomingText, session, cancellationToken: ct).ConfigureAwait(false);
                    orderResult = JsonSerializer.Deserialize<OrderExtractionResult>(response.Text, new JsonSerializerOptions(JsonSerializerDefaults.Web));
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

                using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId))
                {
                    var session = await _customerReplyAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
                    var response = await _customerReplyAgent.RunAsync(incomingText, session, cancellationToken: ct).ConfigureAwait(false);
                    customerReplyResult = JsonSerializer.Deserialize<CustomerReplyResult>(response.Text, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                }
            }
        }

        // 4. Guardrail validation
        GuardrailOutcome outcome;
        string guardrailReason;
        string? replyTextToSend = null;

        if (ranOrderAgent && orderResult is not null)
        {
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

        // 5. Persist
        if (ranOrderAgent && orderResult is not null)
        {
            await PersistOrderDraftAsync(tenantId, conversationId, orderResult, ct).ConfigureAwait(false);
        }

        // 6. Send customer-facing reply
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

            try
            {
                await _outboundMessageService.SendAsync(
                    tenantId,
                    conversationId,
                    replyTextToSend,
                    agentId: null,
                    clientMessageId: Guid.NewGuid(),
                    senderType: MessageSenderTypes.Ai,
                    cancellationToken: ct).ConfigureAwait(false);
                
                _logger.LogInformation("[US2] Waiting for customer reply");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "AiMessageOrchestrator: Failed to send outbound reply for Tenant {TenantId}, Conversation {ConversationId}",
                    tenantId, conversationId);
            }
        }
        else
        {
            _logger.LogWarning(
                "AiMessageOrchestrator: Outbound reply suppressed for Tenant {TenantId}, Conversation {ConversationId}. Outcome={Outcome}, HasReplyText={HasReplyText}, IsSilent={IsSilent}",
                tenantId, conversationId, outcome, !string.IsNullOrWhiteSpace(replyTextToSend), isSilent);
        }

        // 7. Explicitly append the turn to the session cache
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
            _logger.LogError(
                ex,
                "AiMessageOrchestrator: Unhandled error processing AI turn for Message {MessageId}, Tenant {TenantId}, Conversation {ConversationId}. Degrading gracefully.",
                messageId, tenantId, conversationId);
            return; // Failed turn should degrade to "no AI response this time"
        }

        // 7. Push SignalR inbox notification AFTER commit succeeds (wrapped in try/catch)
        try
        {
            var conv = await _unitOfWork.Conversations.GetByIdAsync(tenantId, conversationId, ct).ConfigureAwait(false);
            var channel = conv != null ? await _unitOfWork.Channels.GetByIdAsync(tenantId, conv.ChannelId, ct).ConfigureAwait(false) : null;

            if (conv != null && channel != null)
            {
                var unreadCounts = await _unitOfWork.Conversations
                    .GetUnreadCountsAsync(tenantId, channel.Id, ct)
                    .ConfigureAwait(false);

                await _inboxHubService.SendReceiveMessageAsync(tenantId, new ReceiveMessageEventDto
                {
                    Message = BLL.Services.Channels.InboxMapper.ToMessage(message),
                    Conversation = BLL.Services.Channels.InboxMapper.ToSummary(conv, channel),
                    TotalUnreadCount = unreadCounts.TotalUnreadCount,
                    ChannelUnreadCount = unreadCounts.ChannelUnreadCount
                }, ct).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            // Hard Invariant: A SignalR push failure MUST NEVER roll back or break persistence
            _logger.LogError(
                ex,
                "AiMessageOrchestrator: SignalR inbox push failed for Tenant {TenantId}, Conversation {ConversationId}. Persistence remains intact.",
                tenantId, conversationId);
        }
    }

    public async Task<IntentClassificationResult> ClassifyMessageAsync(
        Guid tenantId,
        Guid conversationId,
        string customerMessage,
        CancellationToken ct = default)
    {
        _logger.LogInformation("AiMessageOrchestrator: Classifying message: {Message}", customerMessage);
        
        using (TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId))
        {
            var session = await _orchestratorAgent.CreateSessionAsync(cancellationToken: ct).ConfigureAwait(false);
            var response = await _orchestratorAgent.RunAsync(customerMessage, session, cancellationToken: ct).ConfigureAwait(false);
            return JsonSerializer.Deserialize<IntentClassificationResult>(response.Text, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        }
    }

    // ── Helper Methods ────────────────────────────────────────────────────────

    private static bool IsCancellation(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return false;
        var norm = message.Trim().ToLowerInvariant();
        return norm == "cancel" || norm == "cancel order" || norm == "cancel purchase" 
            || norm == "clear cart" || norm == "clear" || norm == "إلغاء" || norm == "الغاء" || norm == "تراجع";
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

    private static bool IsDraftInState(string? aiMetaJson, bool requiresCustomerResponse, bool isOrderComplete)
    {
        if (string.IsNullOrWhiteSpace(aiMetaJson)) return false;

        try
        {
            using var doc = JsonDocument.Parse(aiMetaJson);
            if (doc.RootElement.TryGetProperty("reply", out var replyElement))
            {
                bool reqResp = replyElement.TryGetProperty("requiresCustomerResponse", out var rProp) && rProp.GetBoolean();
                bool complete = replyElement.TryGetProperty("isOrderComplete", out var cProp) && cProp.GetBoolean();

                return reqResp == requiresCustomerResponse && complete == isOrderComplete;
            }
        }
        catch (JsonException)
        {
            // Ignore parse errors on malformed legacy AiMeta
        }

        return false;
    }

    private async Task PersistOrderDraftAsync(
        Guid tenantId,
        Guid conversationId,
        OrderExtractionResult orderResult,
        CancellationToken ct)
    {
        await _orderDraftPersistenceService.PersistOrderDraftAsync(tenantId, conversationId, orderResult, ct).ConfigureAwait(false);
    }
}
