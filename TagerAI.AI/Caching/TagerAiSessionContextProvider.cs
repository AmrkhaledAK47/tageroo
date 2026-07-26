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
/// Combines customer/order context injection (System message framing) and conversation history
/// into a single <see cref="AIContextProvider"/> execution, eliminating redundant Redis calls
/// and guaranteeing proper message ordering:
/// <list type="number">
///   <item>Customer context summary (System message framing at index 0)</item>
///   <item>Recent conversation dialogue history (up to last 15 messages)</item>
/// </list>
///
/// Per-session identity (TenantId, ConversationId) is passed via the static
/// <see cref="SessionContext"/> helper that uses <see cref="AsyncLocal{T}"/> — the caller
/// (AiMessageOrchestrator, built in Prompt 4) MUST call
/// <c>TagerAiSessionContextProvider.SessionContext.Set(tenantId, conversationId)</c>
/// BEFORE calling <c>RunAsync</c> and dispose the scope after the call returns.
/// </summary>
public sealed class TagerAiSessionContextProvider : AIContextProvider
{
    private const int HistoryCap = 15;

    /// <summary>
    /// Ambient per-call identity. Singleton-safe: each async call flow has its own slot.
    /// </summary>
    public static class SessionContext
    {
        private static readonly AsyncLocal<(Guid TenantId, Guid ConversationId)?> _current = new();

        /// <summary>Sets the current flow's (tenantId, conversationId) and returns a scope that clears it on dispose.</summary>
        public static IDisposable Set(Guid tenantId, Guid conversationId)
        {
            _current.Value = (tenantId, conversationId);
            return new Scope();
        }

        internal static bool TryGet(out Guid tenantId, out Guid conversationId)
        {
            var value = _current.Value;
            if (value is null)
            {
                tenantId = default;
                conversationId = default;
                return false;
            }

            tenantId = value.Value.TenantId;
            conversationId = value.Value.ConversationId;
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
    /// Reads the session snapshot from Redis once (or builds on cold-start), assembling
    /// customer context system message (if present) followed by history dialogue messages.
    /// </summary>
    protected override async ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default)
    {
        if (!SessionContext.TryGet(out var tenantId, out var conversationId))
        {
            if (_options.AllowDevTenantFallback)
            {
                tenantId = DevUiTestingConstants.TenantId;
                conversationId = DevUiTestingConstants.ConversationId;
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
            snapshot = await BuildFreshSnapshotAsync(tenantId, conversationId, cancellationToken)
                .ConfigureAwait(false);
        }

        var contextMessages = new List<ChatMessage>();

        // 1. Frame customer context as System message at the very top
        var contextStr = snapshot.CustomerContext?.ToContextString();
        if (!string.IsNullOrWhiteSpace(contextStr))
        {
            contextMessages.Add(new ChatMessage(ChatRole.System, contextStr));
        }

        // 2. Append capped dialogue history
        var history = snapshot.Messages
            .TakeLast(HistoryCap)
            .Select(m => new ChatMessage(new ChatRole(m.Role), m.Content));
        contextMessages.AddRange(history);

        return new AIContext { Messages = contextMessages };
    }

    // ── StoreAIContextAsync — called AFTER the agent run ─────────────────────

    /// <summary>
    /// Appends new turn messages (excluding system role messages) to the Redis snapshot,
    /// trimming to <see cref="HistoryCap"/>, and sliding TTL.
    /// </summary>
    protected override async ValueTask StoreAIContextAsync(
        InvokedContext context,
        CancellationToken cancellationToken = default)
    {
        if (!SessionContext.TryGet(out var tenantId, out var conversationId))
        {
            if (_options.AllowDevTenantFallback)
            {
                tenantId = DevUiTestingConstants.TenantId;
                conversationId = DevUiTestingConstants.ConversationId;
            }
            else
            {
                return;
            }
        }

        var newTurnMessages = new List<AiSessionMessage>();

        // Extract user request messages (filtering out any system messages)
        if (context.RequestMessages is not null)
        {
            newTurnMessages.AddRange(
                context.RequestMessages
                    .Where(m => m.Role != ChatRole.System)
                    .Select(m => new AiSessionMessage(m.Role.Value, m.Text ?? string.Empty)));
        }

        // Extract assistant response messages (filtering out any system messages)
        if (context.ResponseMessages is not null)
        {
            newTurnMessages.AddRange(
                context.ResponseMessages
                    .Where(m => m.Role != ChatRole.System)
                    .Select(m => new AiSessionMessage(m.Role.Value, m.Text ?? string.Empty)));
        }

        if (newTurnMessages.Count == 0)
        {
            _logger.LogInformation("TagerAiSessionContextProvider.StoreAIContextAsync: 0 new messages to append.");
            return;
        }

        var rolesStr = string.Join(", ", newTurnMessages.Select(m => m.Role));
        _logger.LogInformation("TagerAiSessionContextProvider.StoreAIContextAsync: Appending {Count} new messages. Roles: [{Roles}]", newTurnMessages.Count, rolesStr);

        var snapshot = await _sessionCache.GetAsync(tenantId, conversationId, cancellationToken)
            .ConfigureAwait(false);

        if (snapshot is null)
        {
            _logger.LogDebug(
                "TagerAiSessionContextProvider.StoreAIContextAsync: no snapshot found for " +
                "conversation {ConversationId}; skipping persist.",
                conversationId);
            return;
        }

        var updatedMessages = snapshot.Messages.Concat(newTurnMessages).TakeLast(HistoryCap).ToList();

        var updated = snapshot with
        {
            Messages = updatedMessages,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _sessionCache.SetAsync(updated, cancellationToken).ConfigureAwait(false);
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

        _logger.LogDebug(
            "TagerAiSessionContextProvider: cold-start snapshot built for conversation {ConversationId} " +
            "({MessageCount} messages).",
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
        var orderDraftRepository = scope.ServiceProvider.GetRequiredService<IOrderDraftRepository>();

        try
        {
            var conversation = await orderDraftRepository
                .GetConversationWithCustomerAsync(conversationId, tenantId, cancellationToken)
                .ConfigureAwait(false);

            if (conversation?.Customer is null)
            {
                return new CustomerContextSummary(null, 0, "new", null);
            }

            var customer = conversation.Customer;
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
                RecentOrdersSummary: recentOrderSummary);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "TagerAiSessionContextProvider: failed to build customer context for conversation {ConversationId}. " +
                "Proceeding with empty context.",
                conversationId);
            return new CustomerContextSummary(null, 0, "unknown", null);
        }
    }
}
