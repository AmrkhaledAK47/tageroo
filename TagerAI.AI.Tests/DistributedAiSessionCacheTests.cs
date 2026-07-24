using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TagerAI.AI.Caching;
using TagerAI.Common.Config;

namespace TagerAI.AI.Tests;

public sealed class DistributedAiSessionCacheTests
{
    [Fact]
    public async Task Stores_sessions_with_tenant_and_conversation_isolation()
    {
        var distributedCache = new MemoryDistributedCache(
            Options.Create(new MemoryDistributedCacheOptions()));
        var cache = new DistributedAiSessionCache(
            distributedCache,
            Options.Create(new AiSessionCacheOptions()),
            NullLogger<DistributedAiSessionCache>.Instance);

        var tenantOne = Guid.NewGuid();
        var tenantTwo = Guid.NewGuid();
        var conversationId = Guid.NewGuid();
        var snapshot = new AiSessionSnapshot(
            tenantOne,
            conversationId,
            [new AiSessionMessage("customer", "Hello")],
            DateTimeOffset.UtcNow);

        await cache.SetAsync(snapshot);

        var restored = await cache.GetAsync(tenantOne, conversationId);
        Assert.NotNull(restored);
        Assert.Equal(snapshot.TenantId, restored.TenantId);
        Assert.Equal(snapshot.ConversationId, restored.ConversationId);
        Assert.Equal(snapshot.UpdatedAt, restored.UpdatedAt);
        Assert.Equal(snapshot.Messages, restored.Messages);
        Assert.Null(await cache.GetAsync(tenantTwo, conversationId));
    }

    [Fact]
    public async Task Removes_only_the_requested_session()
    {
        var distributedCache = new MemoryDistributedCache(
            Options.Create(new MemoryDistributedCacheOptions()));
        var cache = new DistributedAiSessionCache(
            distributedCache,
            Options.Create(new AiSessionCacheOptions()),
            NullLogger<DistributedAiSessionCache>.Instance);

        var snapshot = new AiSessionSnapshot(
            Guid.NewGuid(),
            Guid.NewGuid(),
            [new AiSessionMessage("merchant", "Welcome")],
            DateTimeOffset.UtcNow);

        await cache.SetAsync(snapshot);
        await cache.RemoveAsync(snapshot.TenantId, snapshot.ConversationId);

        Assert.Null(await cache.GetAsync(snapshot.TenantId, snapshot.ConversationId));
    }
}
