using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.UnitOfWork;
using Pgvector;

namespace TagerAI.AI.Embeddings;

public class PgVectorEmbeddingService : IEmbeddingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly ILogger<PgVectorEmbeddingService> _logger;

    public PgVectorEmbeddingService(
        IUnitOfWork unitOfWork,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        ILogger<PgVectorEmbeddingService> logger)
    {
        _unitOfWork = unitOfWork;
        _embeddingGenerator = embeddingGenerator;
        _logger = logger;
    }

    public async Task SyncEmbeddingAsync(Guid tenantId, Guid productVariantId, CancellationToken ct = default)
    {
        var variant = await _unitOfWork.ProductVariants.GetByIdWithProductAndCategoryAsync(tenantId, productVariantId, ct).ConfigureAwait(false);
        if (variant is null)
        {
            _logger.LogWarning("PgVectorEmbeddingService: Variant {ProductVariantId} not found for Tenant {TenantId}. Cannot sync embedding.", productVariantId, tenantId);
            return;
        }

        var productName = variant.Product?.Name ?? "";
        var description = variant.Product?.Description ?? "";
        var categoryName = variant.Product?.Category?.Name ?? "";
        var color = variant.Color ?? "";

        var textToEmbed = $"{productName} {description} {categoryName} {color}".Trim();
        if (string.IsNullOrWhiteSpace(textToEmbed))
        {
            _logger.LogWarning("PgVectorEmbeddingService: Text to embed is empty for Variant {ProductVariantId}.", productVariantId);
            return;
        }

        var generated = await _embeddingGenerator.GenerateAsync([textToEmbed], cancellationToken: ct).ConfigureAwait(false);
        var embeddingValue = generated.FirstOrDefault()?.Vector.ToArray();
        
        if (embeddingValue is null || embeddingValue.Length == 0)
        {
            _logger.LogWarning("PgVectorEmbeddingService: Generation returned empty embedding for Variant {ProductVariantId}.", productVariantId);
            return;
        }

        var productEmbedding = new ProductEmbedding
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ProductVariantId = productVariantId,
            Embedding = new Vector(embeddingValue),
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _unitOfWork.ProductEmbeddings.UpsertAsync(productEmbedding, ct).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(ct).ConfigureAwait(false);

        _logger.LogInformation("PgVectorEmbeddingService: Synced embedding for Variant {ProductVariantId}, Tenant {TenantId}.", productVariantId, tenantId);
    }

    public async Task SyncAllForTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        _logger.LogInformation("PgVectorEmbeddingService: Starting backfill for Tenant {TenantId}.", tenantId);

        var activeProducts = await _unitOfWork.Products.GetActiveCatalogForTenantAsync(tenantId).ConfigureAwait(false);
        int successCount = 0;
        int failCount = 0;

        foreach (var product in activeProducts)
        {
            foreach (var variant in product.Variants)
            {
                try
                {
                    await SyncEmbeddingAsync(tenantId, variant.Id, ct).ConfigureAwait(false);
                    successCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "PgVectorEmbeddingService: Failed to sync embedding for Variant {ProductVariantId} during backfill.", variant.Id);
                    failCount++;
                }
            }
        }

        _logger.LogInformation("PgVectorEmbeddingService: Backfill complete for Tenant {TenantId}. Success: {SuccessCount}, Failed: {FailCount}.", tenantId, successCount, failCount);
    }
}
