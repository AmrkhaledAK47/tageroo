using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TagerAI.Common.Config;

namespace TagerAI.AI.Caching;

public sealed class DistributedAiSessionCache : IAiSessionCache
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IDistributedCache _cache;
    private readonly ILogger<DistributedAiSessionCache> _logger;
    private readonly AiSessionCacheOptions _options;

    public DistributedAiSessionCache(
        IDistributedCache cache,
        IOptions<AiSessionCacheOptions> options,
        ILogger<DistributedAiSessionCache> logger)
    {
        _cache = cache;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<AiSessionSnapshot?> GetAsync(
        Guid tenantId,
        Guid conversationId,
        CancellationToken cancellationToken = default)
    {
        var key = BuildKey(tenantId, conversationId);
        var payload = await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false);
        if (payload is null)
        {
            return null;
        }

        try
        {
            var snapshot = JsonSerializer.Deserialize<AiSessionSnapshot>(payload, JsonOptions);
            if (snapshot is null ||
                snapshot.TenantId != tenantId ||
                snapshot.ConversationId != conversationId)
            {
                await _cache.RemoveAsync(key, cancellationToken).ConfigureAwait(false);
                return null;
            }

            return snapshot;
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(
                exception,
                "Discarding an invalid AI session cache entry for tenant {TenantId} and conversation {ConversationId}.",
                tenantId,
                conversationId);
            await _cache.RemoveAsync(key, cancellationToken).ConfigureAwait(false);
            return null;
        }
    }

    public Task SetAsync(
        AiSessionSnapshot snapshot,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var payload = JsonSerializer.SerializeToUtf8Bytes(snapshot, JsonOptions);
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_options.TimeToLiveMinutes)
        };

        return _cache.SetAsync(
            BuildKey(snapshot.TenantId, snapshot.ConversationId),
            payload,
            cacheOptions,
            cancellationToken);
    }

    public Task RemoveAsync(
        Guid tenantId,
        Guid conversationId,
        CancellationToken cancellationToken = default) =>
        _cache.RemoveAsync(BuildKey(tenantId, conversationId), cancellationToken);

    private string BuildKey(Guid tenantId, Guid conversationId) =>
        $"{_options.KeyPrefix}{tenantId:N}:{conversationId:N}";
}
