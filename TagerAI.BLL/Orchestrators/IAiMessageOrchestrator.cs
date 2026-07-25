using System.Threading;
using System.Threading.Tasks;
using TagerAI.AI.Models.Responses;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns the Sprint 1 live path: classify an inbound message via OrchestratorAgent,
/// branch to OrderAgent or CustomerReplyAgent, run guardrails, then persist the
/// draft and/or send — all without the agent layer touching persistence directly.
/// </summary>
/// <remarks>
/// Implementation stories: US-1 (routing), US-2 (order extraction), US-3 (reply
/// suggestions), US-4 (guardrails), US-5 (complaint urgent-tag) — all AI-SYS-01/02/03.
/// </remarks>
public interface IAiMessageOrchestrator
{
    // TODO (AI-SYS-01): add HandleIncomingMessageAsync(Guid tenantId, Guid conversationId,
    //                   Guid messageId, CancellationToken ct) once the agent interfaces exist.
    Task<object> HandleIncomingMessageAsync(System.Collections.Generic.IEnumerable<string> conversationMessages, CancellationToken ct = default);
    Task<IntentClassificationResult> ClassifyMessageAsync(string customerMessage, CancellationToken ct = default);
}
