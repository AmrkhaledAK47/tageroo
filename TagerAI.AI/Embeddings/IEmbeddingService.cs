using System;
using System.Threading;
using System.Threading.Tasks;

namespace TagerAI.AI.Embeddings;

public class ProductEmbeddingStats
{
    public int Processed { get; set; }
    public int Generated { get; set; }
    public int Skipped { get; set; }
    public int Failed { get; set; }
}

public interface IEmbeddingService
{
    Task SyncEmbeddingAsync(Guid tenantId, Guid productVariantId, bool skipIfExists = false, CancellationToken ct = default);
    Task SyncAllForTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<ProductEmbeddingStats> GenerateProductEmbeddingsAsync(Guid tenantId, CancellationToken ct = default);
}
