using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.AI.Models.Responses;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Sticky-routing entry point that ties OrchestratorAgent, OrderAgent, and CustomerReplyAgent
/// together through the shared session/context layer, runs deterministic guardrails,
/// persists order drafts, and sends customer replies.
/// </summary>
public interface IAiMessageOrchestrator
{
    Task HandleIncomingMessageAsync(
        Guid tenantId,
        Guid conversationId,
        Guid messageId,
        CancellationToken ct = default);

    Task<IntentClassificationResult> ClassifyMessageAsync(
        Guid tenantId,
        Guid conversationId,
        string customerMessage,
        CancellationToken ct = default);
}
