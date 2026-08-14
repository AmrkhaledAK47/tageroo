namespace TagerAI.BLL.Jobs;

public interface IAiInsightsJob
{
    Task ProcessAsync(Guid tenantId, Guid customerId, Guid? conversationId = null, CancellationToken ct = default);
}