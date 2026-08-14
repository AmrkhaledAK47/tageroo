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

    /// <summary>
    /// Generates and upserts the embedding for a single product variant.
    /// </summary>
    /// <param name="skipIfExists">
    /// When <c>true</c>, skips generation if an embedding already exists for this variant
    /// (idempotent backfill path). When <c>false</c> (default), always regenerates
    /// (forced-sync path used by <see cref="SyncAllForTenantAsync"/>).
    /// </param>
    public async Task SyncEmbeddingAsync(
        Guid tenantId,
        Guid productVariantId,
        bool skipIfExists = false,
        CancellationToken ct = default)
    {
        if (skipIfExists)
        {
            var existing = await _unitOfWork.ProductEmbeddings
                .GetByProductVariantIdAsync(tenantId, productVariantId, ct)
                .ConfigureAwait(false);
            if (existing is not null)
            {
                _logger.LogInformation(
                    "PgVectorEmbeddingService: Embedding already exists for Variant {ProductVariantId}; skipping.",
                    productVariantId);
                return;
            }
        }

        var variant = await _unitOfWork.ProductVariants
            .GetByIdWithProductAndCategoryAsync(tenantId, productVariantId, ct)
            .ConfigureAwait(false);
        if (variant is null)
        {
            _logger.LogWarning(
                "PgVectorEmbeddingService: Variant {ProductVariantId} not found for Tenant {TenantId}. Cannot sync embedding.",
                productVariantId, tenantId);
            return;
        }

        var productName    = variant.Product?.Name ?? "";
        var description    = variant.Product?.Description ?? "";
        var categoryName   = variant.Product?.Category?.Name ?? "";
        var color          = variant.Color ?? "";

        var textToEmbed = $"{productName} {description} {categoryName} {color}".Trim();
        if (string.IsNullOrWhiteSpace(textToEmbed))
        {
            _logger.LogWarning(
                "PgVectorEmbeddingService: Text to embed is empty for Variant {ProductVariantId}.",
                productVariantId);
            return;
        }

        var generated = await _embeddingGenerator
            .GenerateAsync([textToEmbed], cancellationToken: ct)
            .ConfigureAwait(false);
        var embeddingValue = generated.FirstOrDefault()?.Vector.ToArray();

        if (embeddingValue is null || embeddingValue.Length == 0)
        {
            _logger.LogWarning(
                "PgVectorEmbeddingService: Generation returned empty embedding for Variant {ProductVariantId}.",
                productVariantId);
            return;
        }

        var productEmbedding = new ProductEmbedding
        {
            Id               = Guid.NewGuid(),
            TenantId         = tenantId,
            ProductVariantId = productVariantId,
            Embedding        = new Vector(embeddingValue),
            CreatedAt        = DateTimeOffset.UtcNow,
            UpdatedAt        = DateTimeOffset.UtcNow
        };

        await _unitOfWork.ProductEmbeddings.UpsertAsync(productEmbedding, ct).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(ct).ConfigureAwait(false);

        _logger.LogInformation(
            "PgVectorEmbeddingService: Synced embedding for Variant {ProductVariantId}, Tenant {TenantId}.",
            productVariantId, tenantId);
    }

    /// <summary>
    /// Backfills embeddings for every active product variant in the tenant,
    /// always regenerating (skipIfExists = false).
    /// Triggered by POST /api/ai/sync-embeddings/{tenantId}.
    /// </summary>
    public async Task SyncAllForTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        _logger.LogInformation("PgVectorEmbeddingService: Starting backfill for Tenant {TenantId}.", tenantId);

        var activeProducts = await _unitOfWork.Products
            .GetActiveCatalogForTenantAsync(tenantId)
            .ConfigureAwait(false);

        var successCount = 0;
        var failCount    = 0;

        foreach (var product in activeProducts)
        {
            foreach (var variant in product.Variants)
            {
                try
                {
                    // skipIfExists = false: always regenerate
                    await SyncEmbeddingAsync(tenantId, variant.Id, skipIfExists: false, ct).ConfigureAwait(false);
                    successCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "PgVectorEmbeddingService: Failed to sync embedding for Variant {ProductVariantId} during backfill.",
                        variant.Id);
                    failCount++;
                }
            }
        }

        _logger.LogInformation(
            "PgVectorEmbeddingService: Backfill complete for Tenant {TenantId}. Success: {SuccessCount}, Failed: {FailCount}.",
            tenantId, successCount, failCount);
    }

    /// <summary>
    /// Generates embeddings for all variants that do not yet have one (idempotent).
    /// Delegates per-variant work to <see cref="SyncEmbeddingAsync"/> with skipIfExists = true.
    /// Triggered by POST /api/ai/generate-product-embeddings/{tenantId}.
    /// </summary>
    public async Task<ProductEmbeddingStats> GenerateProductEmbeddingsAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        var stats = new ProductEmbeddingStats();
        _logger.LogInformation("[US2] Embedding generation started for Tenant {TenantId}.", tenantId);

        try
        {
            var activeProducts = await _unitOfWork.Products
                .GetActiveCatalogForTenantAsync(tenantId)
                .ConfigureAwait(false);

            foreach (var product in activeProducts)
            {
                foreach (var variant in product.Variants)
                {
                    stats.Processed++;
                    try
                    {
                        // Check upfront so we can track the Skipped counter accurately;
                        // SyncEmbeddingAsync with skipIfExists=true would also skip, but
                        // wouldn't increment the stats counter here.
                        var existing = await _unitOfWork.ProductEmbeddings
                            .GetByProductVariantIdAsync(tenantId, variant.Id, ct)
                            .ConfigureAwait(false);

                        if (existing is not null)
                        {
                            _logger.LogInformation("[US2] Embedding already exists for Variant {ProductVariantId}; skipping.", variant.Id);
                            stats.Skipped++;
                            continue;
                        }

                        // skipIfExists = false here because we already checked above;
                        // avoids a redundant second DB read inside SyncEmbeddingAsync.
                        await SyncEmbeddingAsync(tenantId, variant.Id, skipIfExists: false, ct).ConfigureAwait(false);
                        stats.Generated++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[US2] Failed processing Variant {ProductVariantId}", variant.Id);
                        stats.Failed++;
                    }
                }
            }

            _logger.LogInformation("[US2] Completed. Processed={Processed} Generated={Generated} Skipped={Skipped} Failed={Failed}",
                stats.Processed, stats.Generated, stats.Skipped, stats.Failed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[US2] Failed generating embeddings for Tenant {TenantId}", tenantId);
        }

        return stats;
    }
}
