namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns persisting <c>MemoryAgent</c> output: a running conversation summary written
/// to the new <c>conversation_summaries</c> table.
/// </summary>
/// <remarks>
/// Implementation story: US-8 (AI-SYS-08) — background path, triggered on order-confirm
/// and daily. The summary becomes optional extra context for the live-path agents; it is
/// not a replacement for the last-N-messages context they already load.
/// </remarks>
public interface IAiMemoryOrchestrator
{
    // TODO (AI-SYS-08): add SummarizeConversationAsync(Guid tenantId, Guid conversationId,
    //                   CancellationToken ct) once MemoryAgent interface exists.
}
