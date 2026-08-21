using System;
using System.Threading;
using System.Threading.Tasks;

namespace TagerAI.BLL.Jobs.ProductEmbeddingJob;

public interface IProductEmbeddingJob
{
    /// <summary>
    /// Synchronizes embeddings for all active variants of a specific product.
    /// </summary>
    Task SyncProductEmbeddingsAsync(Guid tenantId, Guid productId, CancellationToken ct = default);

    /// <summary>
    /// Synchronizes the embedding for a single specific variant.
    /// </summary>
    Task SyncVariantEmbeddingAsync(Guid tenantId, Guid productVariantId, CancellationToken ct = default);
}
