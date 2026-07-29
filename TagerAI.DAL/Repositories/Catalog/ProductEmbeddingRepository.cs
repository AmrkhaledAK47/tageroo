using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public class ProductEmbeddingRepository : IProductEmbeddingRepository
{
    private readonly AppDbContext _context;

    public ProductEmbeddingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductEmbedding?> GetByProductVariantIdAsync(Guid tenantId, Guid productVariantId, CancellationToken ct = default)
    {
        return await _context.Set<ProductEmbedding>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.ProductVariantId == productVariantId, ct);
    }

    public async Task UpsertAsync(ProductEmbedding embedding, CancellationToken ct = default)
    {
        var existing = await _context.Set<ProductEmbedding>()
            .FirstOrDefaultAsync(e => e.TenantId == embedding.TenantId && e.ProductVariantId == embedding.ProductVariantId, ct);

        if (existing is null)
        {
            await _context.Set<ProductEmbedding>().AddAsync(embedding, ct);
        }
        else
        {
            existing.Embedding = embedding.Embedding;
            existing.UpdatedAt = DateTimeOffset.UtcNow;
            _context.Set<ProductEmbedding>().Update(existing);
        }
    }

    public async Task<List<VariantSimilarityResult>> GetSimilarVariantsAsync(Guid tenantId, Pgvector.Vector queryVector, int limit, CancellationToken ct = default)
    {
        return await _context.Set<ProductEmbedding>()
            .Where(e => e.TenantId == tenantId 
                && e.ProductVariant.Status == "active"
                && e.ProductVariant.Product.Status == "active")
            .OrderBy(e => e.Embedding.CosineDistance(queryVector))
            .Select(e => new VariantSimilarityResult
            {
                ProductVariantId = e.ProductVariantId,
                SimilarityScore = 1.0 - (double)e.Embedding.CosineDistance(queryVector)
            })
            .Take(limit)
            .ToListAsync(ct);
    }
}
