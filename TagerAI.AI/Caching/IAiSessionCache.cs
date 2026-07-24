namespace TagerAI.AI.Caching;

public interface IAiSessionCache
{
    Task<AiSessionSnapshot?> GetAsync(
        Guid tenantId,
        Guid conversationId,
        CancellationToken cancellationToken = default);

    Task SetAsync(
        AiSessionSnapshot snapshot,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(
        Guid tenantId,
        Guid conversationId,
        CancellationToken cancellationToken = default);
}
