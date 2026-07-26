using System;
using System.Threading;
using System.Threading.Tasks;

namespace TagerAI.AI.Embeddings;

public interface IEmbeddingService
{
    Task SyncEmbeddingAsync(Guid tenantId, Guid productVariantId, CancellationToken ct = default);
    Task SyncAllForTenantAsync(Guid tenantId, CancellationToken ct = default);
}
