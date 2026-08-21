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

    /// <summary>
    /// Atomically appends one message to the cached history, trims to
    /// <paramref name="maxMessages"/>, and slides the TTL via <see cref="SetAsync"/>.
    /// Returns the updated snapshot, or <see langword="null"/> if no session exists
    /// yet — the caller must then build a fresh <see cref="AiSessionSnapshot"/> and
    /// call <see cref="SetAsync"/> directly.
    /// </summary>
    Task<AiSessionSnapshot?> AppendMessageAsync(
        Guid tenantId,
        Guid conversationId,
        AiSessionMessage message,
        int maxMessages = 15,
        CancellationToken cancellationToken = default);
}
