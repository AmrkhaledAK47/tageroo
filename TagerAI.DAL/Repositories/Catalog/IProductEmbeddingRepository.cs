using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public interface IProductEmbeddingRepository
{
    Task<ProductEmbedding?> GetByProductVariantIdAsync(Guid tenantId, Guid productVariantId, CancellationToken ct = default);
    Task UpsertAsync(ProductEmbedding embedding, CancellationToken ct = default);
}
