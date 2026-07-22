using Microsoft.Extensions.Logging;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns the Sprint 1 live path for AI-driven message handling:
///   OrchestratorAgent (classify) → OrderAgent or CustomerReplyAgent (draft) →
///   GuardrailService (validate) → persist OrderDraft / push inbox notification.
///
/// The orchestrator is the only layer that persists and sends — agents never write
/// directly to the database or trigger a send themselves.
/// </summary>
/// <remarks>
/// Implementation stories: US-1 through US-5 (AI-SYS-01, AI-SYS-02, AI-SYS-03).
/// Registered as Scoped — one instance per incoming webhook request.
/// </remarks>
public class AiMessageOrchestrator : IAiMessageOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AiMessageOrchestrator> _logger;

    // TODO (AI-SYS-01): inject IOrchestratorAgent (keyed IChatClient wrapper) once
    //                   the agent interface is defined in TagerAI.AI/Agents/.

    // TODO (AI-SYS-02): inject IOrderAgent once defined in TagerAI.AI/Agents/.

    // TODO (AI-SYS-03): inject ICustomerReplyAgent once defined in TagerAI.AI/Agents/.

    // TODO (AI-SYS-01): inject IGuardrailService once defined in TagerAI.AI/Guardrails/.

    // IUnitOfWork already exposes the following repos needed by this orchestrator:
    //   _unitOfWork.OrderDrafts      — upsert the AI-populated OrderDraft (US-2)
    //   _unitOfWork.Conversations    — load conversation context (US-1)
    //   _unitOfWork.Messages         — load last-N messages for session context (US-1)
    //   _unitOfWork.Customers        — load CRM summary for session context (US-1)
    //   _unitOfWork.Orders           — load last-3 orders for session context (US-1)
    //   _unitOfWork.FeatureFlags     — read ai_auto_send tenant flag (US-6 stretch)

    // TODO (AI-SYS-04): inject IProductEmbeddingRepository (Repositories/Catalog/)
    //                   once ProductEmbeddingRepository.cs is created in AI-SYS-04.
    //                   Used by search_active_products tool resolution.

    public AiMessageOrchestrator(
        IUnitOfWork unitOfWork,
        ILogger<AiMessageOrchestrator> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    // TODO (AI-SYS-01): implement HandleIncomingMessageAsync(Guid tenantId,
    //                   Guid conversationId, Guid messageId, CancellationToken ct).
    //                   Signature is deferred until agent interfaces exist so that
    //                   the method signature can match the agent output types exactly.
}
