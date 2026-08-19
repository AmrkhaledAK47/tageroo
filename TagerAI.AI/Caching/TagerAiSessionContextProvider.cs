using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TagerAI.DAL.Repositories.Messaging;
using TagerAI.DAL.Repositories.Orders;
using TagerAI.Common.Config;
using Microsoft.Extensions.Options;
using System;

namespace TagerAI.AI.Caching;

/// <summary>
/// Unified Redis-backed session &amp; context provider for all live agents (OrchestratorAgent,
/// OrderAgent, CustomerReplyAgent).
///
/// Combines customer/order context injection (System message framing), conversation history,
/// AND the current user message into a single <see cref="AIContextProvider"/> execution,
/// guaranteeing the only correct LLM message ordering:
/// <list type="number">
///   <item>Customer context summary (System message framing at index 0)</item>
///   <item>Recent conversation dialogue history (up to last 15 messages)</item>
///   <item>Current incoming user message (LAST — most recent, highest recency weight)</item>
/// </list>
///
/// Because <see cref="AIContextProvider"/> messages are APPENDED by the framework after the
/// caller's <c>RunAsync</c> input, the orchestrator MUST call <c>RunAsync(session)</c>
/// (the no-message overload) so that the current user message is not inserted at position [1].
/// The current user message is instead carried via <see cref="SessionContext"/> and appended
/// here at the end, ensuring the LLM always receives [Prompt, Context, History, CurrentMsg].
///
/// Per-session identity (TenantId, ConversationId, IncomingText) is passed via the static
/// <see cref="SessionContext"/> helper that uses <see cref="AsyncLocal{T}"/> — the caller
/// (AiMessageOrchestrator) MUST call
/// <c>TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId, incomingText)</c>
/// BEFORE calling <c>RunAsync</c> and dispose the scope after the call returns.
/// </summary>
public sealed class TagerAiSessionContextProvider : AIContextProvider
{
    private const int HistoryCap = 15;

    /// <summary>
    /// Ambient per-call identity + current message. Singleton-safe: each async call flow has its own slot.
    /// </summary>
    public static class SessionContext
    {
        private static readonly AsyncLocal<(Guid TenantId, Guid ConversationId, string IncomingText)?> _current = new();

        /// <summary>
        /// Sets the current flow's (tenantId, conversationId, incomingText) and returns a scope that clears it on dispose.
        /// The incomingText is the raw customer message for this turn. It will be injected as the
        /// LAST user message in the LLM array by <see cref="ProvideAIContextAsync"/>, ensuring
        /// correct recency positioning after context and history.
        /// </summary>
        public static IDisposable Set(Guid tenantId, Guid conversationId, string incomingText)
        {
            _current.Value = (tenantId, conversationId, incomingText);
            return new Scope();
        }

        internal static bool TryGet(out Guid tenantId, out Guid conversationId, out string incomingText)
        {
            var value = _current.Value;
            if (value is null)
            {
                tenantId = default;
                conversationId = default;
                incomingText = string.Empty;
                return false;
            }

            tenantId = value.Value.TenantId;
            conversationId = value.Value.ConversationId;
            incomingText = value.Value.IncomingText;
            return true;
        }

        private sealed class Scope : IDisposable
        {
            public void Dispose() => _current.Value = null;
        }
    }

    // ── AIContextProvider contract ────────────────────────────────────────────
    public override IReadOnlyList<string> StateKeys =>
        ["tagerai:session:tenantId", "tagerai:session:conversationId"];

    // ── Dependencies ─────────────────────────────────────────────────────────
    private readonly IAiSessionCache _sessionCache;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TagerAiSessionContextProvider> _logger;
    private readonly AiToolsOptions _options;

    public TagerAiSessionContextProvider(
        IAiSessionCache sessionCache,
        IServiceProvider serviceProvider,
        IOptions<AiToolsOptions> options,
        ILogger<TagerAiSessionContextProvider> logger)
    {
        _sessionCache = sessionCache;
        _serviceProvider = serviceProvider;
        _options = options.Value;
        _logger = logger;
    }

    // ── ProvideAIContextAsync — called BEFORE the agent run ──────────────────

    /// <summary>
    /// Reads the session snapshot from Redis once (or builds on cold-start), assembling the full
    /// LLM context in the correct order:
    /// [0] Customer context system message (framing)
    /// [1..N] Dialogue history (up to last 15 turns)
    /// [N+1] Current user message (injected last for correct recency weighting)
    ///
    /// The current user message is carried here via <see cref="SessionContext"/> rather than
    /// via RunAsync — this prevents the framework from inserting it at position [1] before
    /// context and history, which is the confirmed root cause of the message ordering bug.
    /// </summary>
    protected override async ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default)
    {
        if (!SessionContext.TryGet(out var tenantId, out var conversationId, out var incomingText))
        {
            if (_options.AllowDevTenantFallback)
            {
                tenantId = DevUiTestingConstants.TenantId;
                conversationId = DevUiTestingConstants.ConversationId;
                incomingText = string.Empty;
                _logger.LogWarning(
                    "TagerAiSessionContextProvider: no ambient session context found. " +
                    "Using DevUI fallback for Tenant {TenantId}, Conversation {ConversationId}.", tenantId, conversationId);
            }
            else
            {
                _logger.LogWarning(
                    "TagerAiSessionContextProvider: no ambient session context found. " +
                    "Call TagerAiSessionContextProvider.SessionContext.Set() before RunAsync.");
                return new AIContext();
            }
        }

        var snapshot = await _sessionCache.GetAsync(tenantId, conversationId, cancellationToken)
            .ConfigureAwait(false);

        if (snapshot is null)
        {
            _logger.LogInformation("TagerAiSessionContextProvider: Cache miss for Conversation {ConversationId}. Building context for the first time...", conversationId);
            snapshot = await BuildFreshSnapshotAsync(tenantId, conversationId, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            _logger.LogDebug("TagerAiSessionContextProvider: Cache hit for Conversation {ConversationId}. Loaded existing context from cache.", conversationId);
        }

        var contextMessages = new List<ChatMessage>();

        // 1. Frame customer context as System message at the very top
        var contextStr = snapshot.CustomerContext?.ToContextString();
        if (!string.IsNullOrWhiteSpace(contextStr))
        {
            _logger.LogInformation("TagerAiSessionContextProvider: Appending Customer Context String: {ContextStr}", contextStr);
            contextMessages.Add(new ChatMessage(ChatRole.System, contextStr));
        }

        // 2. Append capped dialogue history
        var history = snapshot.Messages
            .TakeLast(HistoryCap)
            .Select(m => new ChatMessage(new ChatRole(m.Role), m.Content));
        contextMessages.AddRange(history);

        // 3. Append the current user message LAST.
        // This is the root-cause fix for the message ordering bug confirmed by [US2 DEBUG] logs.
        // The framework appends AIContextProvider messages AFTER RunAsync's input, so RunAsync
        // is called with no message (RunAsync(session)) and we inject the current message here
        // at the correct final position.
        if (!string.IsNullOrWhiteSpace(incomingText))
        {
            contextMessages.Add(new ChatMessage(ChatRole.User, incomingText));
        }

        return new AIContext { Messages = contextMessages };
    }

    // ── StoreAIContextAsync — called AFTER the agent run ─────────────────────

    /// <summary>
    /// No-op: Auto-store on every agent run is disabled to prevent phantom turns.
    /// The orchestrator explicitly writes the final user+assistant turn once per message via AppendTurnAsync.
    /// </summary>
    protected override ValueTask StoreAIContextAsync(
        InvokedContext context,
        CancellationToken cancellationToken = default)
    {
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Explicitly appends exactly one user message and (optionally) one assistant message to the session cache.
    /// This replaces the auto-store mechanism to prevent "phantom turns" from discarded agent runs.
    /// </summary>
    public async Task AppendTurnAsync(
        Guid tenantId,
        Guid conversationId,
        string userMessage,
        string? assistantReply,
        CancellationToken cancellationToken = default)
    {
        var snapshot = await _sessionCache.GetAsync(tenantId, conversationId, cancellationToken)
            .ConfigureAwait(false);

        if (snapshot is null)
        {
            _logger.LogDebug(
                "TagerAiSessionContextProvider.AppendTurnAsync: no snapshot found for " +
                "conversation {ConversationId}; skipping persist.",
                conversationId);
            return;
        }

        var newTurnMessages = new List<AiSessionMessage>
        {
            new AiSessionMessage("user", userMessage)
        };

        if (!string.IsNullOrWhiteSpace(assistantReply))
        {
            newTurnMessages.Add(new AiSessionMessage("assistant", assistantReply));
        }

        var updatedMessages = snapshot.Messages.Concat(newTurnMessages).TakeLast(HistoryCap).ToList();

        var updated = snapshot with
        {
            Messages = updatedMessages,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _sessionCache.SetAsync(updated, cancellationToken).ConfigureAwait(false);
        _logger.LogInformation("TagerAiSessionContextProvider.AppendTurnAsync: Appended turn (User + {AssistantPresence}) for Conversation {ConversationId}", 
            assistantReply != null ? "Assistant" : "No Assistant", conversationId);
    }

    /// <summary>
    /// Explicitly updates the CustomerContextSummary in the cache. Used when the AI or a background
    /// process extracts/updates customer profile data mid-conversation (e.g. Phone, Address).
    /// </summary>
    public async Task UpdateCustomerContextAsync(
        Guid tenantId,
        Guid conversationId,
        CustomerContextSummary newContext,
        CancellationToken cancellationToken = default)
    {
        var snapshot = await _sessionCache.GetAsync(tenantId, conversationId, cancellationToken)
            .ConfigureAwait(false);

        if (snapshot is null)
        {
            return;
        }

        var updated = snapshot with
        {
            CustomerContext = newContext,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _sessionCache.SetAsync(updated, cancellationToken).ConfigureAwait(false);
        _logger.LogInformation("TagerAiSessionContextProvider: Updated cached CustomerContext for Conversation {ConversationId}", conversationId);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Cold-start path: loads the last <see cref="HistoryCap"/> messages from Postgres,
    /// builds a <see cref="CustomerContextSummary"/>, writes a fresh snapshot to Redis,
    /// and returns it.
    /// </summary>
    private async Task<AiSessionSnapshot> BuildFreshSnapshotAsync(
        Guid tenantId,
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var messageRepository = scope.ServiceProvider.GetRequiredService<IMessageRepository>();
        
        var result = await messageRepository
            .GetByConversationBeforeAsync(tenantId, conversationId, null, null, HistoryCap, cancellationToken)
            .ConfigureAwait(false);
        var dbMessages = result.Items;

        // Map DB SenderType to AI ChatRole string:
        // SenderType in DB is "customer", "agent", or "ai".
        // Both "agent" (human merchant) and "ai" map to "assistant"; "customer" maps to "user".
        var sessionMessages = dbMessages
            .Select(m => new AiSessionMessage(
                Role: m.SenderType is "agent" or "ai" ? "assistant" : "user",
                Content: m.Content))
            .ToList();

        var customerContext = await BuildCustomerContextAsync(tenantId, conversationId, cancellationToken)
            .ConfigureAwait(false);

        var snapshot = new AiSessionSnapshot(
            TenantId: tenantId,
            ConversationId: conversationId,
            Messages: sessionMessages,
            CustomerContext: customerContext,
            UpdatedAt: DateTimeOffset.UtcNow);

        await _sessionCache.SetAsync(snapshot, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation(
            "TagerAiSessionContextProvider: Context built for the first time for conversation {ConversationId} " +
            "({MessageCount} historical messages loaded).",
            conversationId,
            sessionMessages.Count);

        return snapshot;
    }

    private async Task<CustomerContextSummary> BuildCustomerContextAsync(
        Guid tenantId,
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        
        var tenantAccessor = scope.ServiceProvider.GetRequiredService<TagerAI.Common.Tenancy.ICurrentTenantAccessor>();
        using var _ = tenantAccessor.UseTenant(tenantId);
        
        var orderDraftRepository = scope.ServiceProvider.GetRequiredService<IOrderDraftRepository>();

        try
        {
            var conversation = await orderDraftRepository
                .GetConversationWithCustomerAsync(conversationId, tenantId, cancellationToken)
                .ConfigureAwait(false);

            if (conversation is null)
            {
                _logger.LogWarning("TagerAiSessionContextProvider: GetConversationWithCustomerAsync returned NULL for Conversation {ConversationId}, Tenant {TenantId}", conversationId, tenantId);
                return new CustomerContextSummary(null, 0, "new", null, null, null);
            }
            if (conversation.Customer is null)
            {
                _logger.LogWarning("TagerAiSessionContextProvider: Conversation {ConversationId} was found, but Customer is NULL!", conversationId);
                return new CustomerContextSummary(null, 0, "new", null, null, null);
            }

            var customer = conversation.Customer;
            _logger.LogInformation("TagerAiSessionContextProvider: Loaded Customer {CustomerId} with Phone='{Phone}', Address='{Address}' for Conversation {ConversationId}", customer.Id, customer.Phone, customer.Address, conversationId);
            
            var tier = customer.TotalOrders >= 5 ? "VIP" : customer.TotalOrders >= 1 ? "returning" : "new";

            string? recentOrderSummary = null;
            var draft = await orderDraftRepository
                .GetByConversationIdAsync(conversationId, tenantId, cancellationToken)
                .ConfigureAwait(false);

            if (draft is not null && draft.Items != "[]")
            {
                recentOrderSummary = $"In-progress draft with source='{draft.Source}'.";
            }

            return new CustomerContextSummary(
                CustomerName: customer.Name,
                TotalOrders: customer.TotalOrders,
                CustomerTier: tier,
                RecentOrdersSummary: recentOrderSummary,
                Phone: customer.Phone,
                ShippingAddress: customer.Address);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "TagerAiSessionContextProvider: failed to build customer context for conversation {ConversationId}. " +
                "Proceeding with empty context.",
                conversationId);
            return new CustomerContextSummary(null, 0, "unknown", null, null, null);
        }
    }
}

