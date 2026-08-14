using Microsoft.Extensions.Logging;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns persisting the output of <c>MerchantTasksAgent</c> (Sprint 2, US-7):
///   - AI-derived behavioral tags → written to <c>customer_tag_relations</c>
///     with <c>source = 'ai'</c> (never overwrites merchant-set tags).
///   - Customer preference facts → written to the new <c>customer_insights</c>
///     table, keyed by (tenant_id, customer_id, insight_key), upserted per key.
///
/// Runs on order-confirm trigger or daily schedule — never on the live message path.
/// The agent returns structured data; this orchestrator decides to persist it via
/// the normal Repository/UoW pattern. The agent never writes directly.
/// </summary>
/// <remarks>
/// Implementation story: US-7 (AI-SYS-07).
/// Registered as Scoped.
/// </remarks>
public class AiInsightsOrchestrator : IAiInsightsOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AiInsightsOrchestrator> _logger;

    // TODO (AI-SYS-07): inject IMerchantTasksAgent (keyed IChatClient wrapper) once
    //                   the agent interface is defined in TagerAI.AI/Agents/.

    // TODO (AI-SYS-07): inject IGetCustomerHistoryTool once defined in
    //                   TagerAI.AI/Tools/ — the agent uses it to load past orders
    //                   and existing tags before producing new ones.

    // IUnitOfWork already exposes the following repos needed by this orchestrator:
    //   _unitOfWork.Customers    — load customer record for MerchantTasksAgent input
    //   _unitOfWork.Orders       — load order history for behavioral pattern analysis

    // Note: CustomerTagRelation currently has no IUnitOfWork-exposed repository.
    // CustomerTagService hits AppDbContext directly (see Services/CustomerTag/).
    // TODO (AI-SYS-07): either add ICustomerTagRelationRepository to IUnitOfWork
    //                   or inject AppDbContext here to write source='ai' tag relations,
    //                   whichever pattern the team decides before AI-SYS-07 starts.

    // TODO (AI-SYS-08): inject ICustomerInsightRepository (Repositories/Catalog/ or a
    //                   new Repositories/CRM/ folder) once CustomerInsightRepository.cs
    //                   is created in AI-SYS-08 and added to IUnitOfWork.

    public AiInsightsOrchestrator(
        IUnitOfWork unitOfWork,
        ILogger<AiInsightsOrchestrator> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task RunForCustomerAsync(Guid tenantId, Guid customerId, CancellationToken ct = default)
    {
        // TODO (US-7 / AI-SYS-08): call IMerchantTasksAgent + GetCustomerHistoryTool,
        // then upsert results into customer_tag_relations (source='ai') and customer_insights.
        _logger.LogInformation(
            "AiInsightsOrchestrator.RunForCustomerAsync stub invoked: TenantId={TenantId}, CustomerId={CustomerId} — awaiting US-7/AI-SYS-08 implementation.",
            tenantId, customerId);

        await Task.CompletedTask;
    }
}