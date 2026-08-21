namespace TagerAI.BLL.Orchestrators;

public interface IAiInsightsOrchestrator
{
    Task RunForCustomerAsync(Guid tenantId, Guid customerId, Guid? conversationId = null, CancellationToken ct = default);
}