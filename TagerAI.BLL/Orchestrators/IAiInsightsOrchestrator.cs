namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns persisting <c>MerchantTasksAgent</c> output: AI-derived behavioral tags written
/// to <c>customer_tag_relations</c> (source = 'ai') and preference facts written to the
/// new <c>customer_insights</c> table.
/// </summary>
/// <remarks>
/// Implementation story: US-7 (AI-SYS-07) — background path, triggered on order-confirm
/// or daily schedule. Never runs on the live message path.
/// </remarks>
public interface IAiInsightsOrchestrator
{
    // TODO (AI-SYS-07): add RunForCustomerAsync(Guid tenantId, Guid customerId,
    //                   CancellationToken ct) once MerchantTasksAgent interface exists.
}
