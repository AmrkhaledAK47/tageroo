using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.AI.Agents;
using TagerAI.AI.Caching;
using TagerAI.AI.Guardrails;
using TagerAI.AI.Models.Enums;
using TagerAI.AI.Models.Responses;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;
using Microsoft.Agents.AI;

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
        // Design Decision: We inspect draft.AiMeta by deserializing the JSON blob stored on the existing OrderDraft row.
        // Because GetByConversationIdAsync already fetches the OrderDraft row, deserializing the lightweight AiMeta string in memory
        // is extremely fast (zero additional I/O roundtrips or schema migrations) and accurately tells us if RequiresCustomerResponse == true
        // and IsOrderComplete == false.
        var existingDraft = await _unitOfWork.OrderDrafts
            .GetByConversationIdAsync(conversationId, tenantId, ct)
            .ConfigureAwait(false);

        bool isOrderInProgress = false;
        if (existingDraft is not null && (existingDraft.Source == "ai_extracted" || existingDraft.Source == "ai"))
        {
            isOrderInProgress = IsDraftInState(existingDraft.AiMeta, requiresCustomerResponse: true, isOrderComplete: false);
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
            // 3a. Active order in progress -> route directly to OrderAgent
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
                _logger.LogInformation(
                    "AiMessageOrchestrator: OrderAgent requested reclassification for Conversation {ConversationId}. Reason: '{Reason}'. Falling through to OrchestratorAgent.",
                    conversationId, orderResult.Reply.ReclassificationReason);

                // Fall through to 3b for this SAME message (pause order agent result, run orchestrator agent)
                ranOrderAgent = false;
                orderResult = null;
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
        if (outcome != GuardrailOutcome.Block && !string.IsNullOrWhiteSpace(replyTextToSend))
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
                "AiMessageOrchestrator: Outbound reply suppressed for Tenant {TenantId}, Conversation {ConversationId}. Outcome={Outcome}, HasReplyText={HasReplyText}",
                tenantId, conversationId, outcome, !string.IsNullOrWhiteSpace(replyTextToSend));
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
        await using var tx = await _unitOfWork.OrderDrafts.BeginTransactionAsync(ct).ConfigureAwait(false);
        try
        {
            var draft = await _unitOfWork.OrderDrafts.GetForUpdateAsync(conversationId, tenantId, ct).ConfigureAwait(false);
            if (draft is null)
            {
                var conv = await _unitOfWork.OrderDrafts.GetConversationWithCustomerAsync(conversationId, tenantId, ct).ConfigureAwait(false);
                if (conv is null)
                {
                    _logger.LogWarning("AiMessageOrchestrator: Cannot persist OrderDraft; conversation {ConversationId} not found.", conversationId);
                    return;
                }

                draft = new OrderDraft
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    ConversationId = conversationId,
                    CustomerId = conv.CustomerId,
                    Source = "ai_extracted",
                    CreatedAt = DateTimeOffset.UtcNow
                };

                await _unitOfWork.OrderDrafts.AddAsync(draft, ct).ConfigureAwait(false);
            }

            draft.Source = "ai_extracted";
            draft.Items = JsonSerializer.Serialize(orderResult.Items);
            draft.AiMeta = JsonSerializer.Serialize(new
            {
                overallConfidence = orderResult.AiMeta.OverallConfidence,
                items = orderResult.AiMeta.Items,
                reply = orderResult.Reply
            });
            draft.UpdatedAt = DateTimeOffset.UtcNow;

            await _unitOfWork.OrderDrafts.SaveChangesAsync(ct).ConfigureAwait(false);
            await tx.CommitAsync(ct).ConfigureAwait(false);

            _logger.LogInformation(
                "AiMessageOrchestrator: Persisted OrderDraft for Tenant {TenantId}, Conversation {ConversationId}",
                tenantId, conversationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "AiMessageOrchestrator: Failed to persist OrderDraft for Tenant {TenantId}, Conversation {ConversationId}",
                tenantId, conversationId);
            throw;
        }
    }
}
