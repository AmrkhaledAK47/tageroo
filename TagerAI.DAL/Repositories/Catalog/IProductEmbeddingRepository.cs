using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public class VariantSimilarityResult
{
    public Guid ProductVariantId { get; set; }
    public double SimilarityScore { get; set; }
}

public interface IProductEmbeddingRepository
{
    Task<ProductEmbedding?> GetByProductVariantIdAsync(Guid tenantId, Guid productVariantId, CancellationToken ct = default);
    Task UpsertAsync(ProductEmbedding embedding, CancellationToken ct = default);
    Task<List<VariantSimilarityResult>> GetSimilarVariantsAsync(Guid tenantId, Pgvector.Vector queryVector, int limit, CancellationToken ct = default);
}
