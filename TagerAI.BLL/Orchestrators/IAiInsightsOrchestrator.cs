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
    // Called from Hangfire on order-confirm. Full persistence logic (customer_insights,
    // customer_tag_relations) lands in US-7 / AI-SYS-08 — this is currently a logged no-op
    // so AI-SYS-07 can wire the trigger without waiting on those.
    Task RunForCustomerAsync(Guid tenantId, Guid customerId, CancellationToken ct = default);
}
