using Microsoft.Extensions.Logging;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns persisting the output of <c>MemoryAgent</c> (Sprint 2, US-8):
///   - Conversation summary text → written to the new <c>conversation_summaries</c>
///     table, one row per (tenant_id, conversation_id), upserted on each run.
///
/// Triggered on order-confirm and on a daily schedule — never on the live message path.
/// The resulting summary is available as optional extra context for the live-path agents
/// (OrderAgent, CustomerReplyAgent); it does not replace the last-N-messages context
/// those agents already load from cache or the database.
/// </summary>
/// <remarks>
/// Implementation story: US-8 (AI-SYS-08).
/// Registered as Scoped.
/// </remarks>
public class AiMemoryOrchestrator : IAiMemoryOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AiMemoryOrchestrator> _logger;

    // TODO (AI-SYS-08): inject IMemoryAgent (keyed IChatClient wrapper) once
    //                   the agent interface is defined in TagerAI.AI/Agents/.

    // TODO (AI-SYS-08): inject IGetConversationMessagesTool once defined in
    //                   TagerAI.AI/Tools/ — the agent uses it to read the full
    //                   message history before producing the summary.

    // IUnitOfWork already exposes the following repos needed by this orchestrator:
    //   _unitOfWork.Conversations    — verify the conversation exists and is tenant-scoped
    //   _unitOfWork.Messages         — load message history for MemoryAgent input

    // TODO (AI-SYS-08): inject IConversationSummaryRepository (Repositories/Messaging/)
    //                   once ConversationSummaryRepository.cs is created in AI-SYS-08
    //                   and the repository is added to IUnitOfWork.

    public AiMemoryOrchestrator(
        IUnitOfWork unitOfWork,
        ILogger<AiMemoryOrchestrator> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task SummarizeConversationAsync(Guid tenantId, Guid conversationId, CancellationToken ct = default)
    {
        // TODO (US-8 / AI-SYS-08): call IMemoryAgent + GetConversationMessagesTool,
        // then upsert into conversation_summaries.
        _logger.LogInformation(
            "AiMemoryOrchestrator.SummarizeConversationAsync stub invoked: TenantId={TenantId}, ConversationId={ConversationId} — awaiting US-8/AI-SYS-08 implementation.",
            tenantId, conversationId);

        await Task.CompletedTask;
    }
}
