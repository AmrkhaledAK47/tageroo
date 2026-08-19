using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TagerAI.AI.Embeddings;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Jobs.ProductEmbeddingJob;

public class ProductEmbeddingJob : IProductEmbeddingJob
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProductEmbeddingJob> _logger;
    private readonly TagerAI.Common.Tenancy.ICurrentTenantAccessor _tenantAccessor;

    public ProductEmbeddingJob(
        IEmbeddingService embeddingService,
        IUnitOfWork unitOfWork,
        ILogger<ProductEmbeddingJob> logger,
        TagerAI.Common.Tenancy.ICurrentTenantAccessor tenantAccessor)
    {
        _embeddingService = embeddingService;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _tenantAccessor = tenantAccessor;
    }

    public async Task SyncProductEmbeddingsAsync(Guid tenantId, Guid productId, CancellationToken ct = default)
    {
        using var _ = _tenantAccessor.UseTenant(tenantId);
        _logger.LogInformation("ProductEmbeddingJob: Starting embedding sync for Product {ProductId}, Tenant {TenantId}", productId, tenantId);

        try
        {
            var variants = await _unitOfWork.ProductVariants.GetByProductIdAsync(tenantId, productId);
            
            if (variants == null || variants.Count == 0)
            {
                _logger.LogInformation("ProductEmbeddingJob: No variants found for Product {ProductId}, Tenant {TenantId}", productId, tenantId);
                return;
            }

            foreach (var variant in variants)
            {
                // Only generate embeddings for active variants of active products? 
                // The AI embedding service actually handles status checking gracefully, but for cost savings,
                // we'll pass all of them and let SyncEmbeddingAsync decide, or we can just run it.
                // SyncEmbeddingAsync creates/updates the embedding row unconditionally.
                await _embeddingService.SyncEmbeddingAsync(tenantId, variant.Id, skipIfExists: false, ct);
            }

            _logger.LogInformation("ProductEmbeddingJob: Completed embedding sync for {VariantCount} variants of Product {ProductId}, Tenant {TenantId}", variants.Count, productId, tenantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ProductEmbeddingJob: Failed to sync embeddings for Product {ProductId}, Tenant {TenantId}", productId, tenantId);
            throw;
        }
    }

    public async Task SyncVariantEmbeddingAsync(Guid tenantId, Guid productVariantId, CancellationToken ct = default)
    {
        using var _ = _tenantAccessor.UseTenant(tenantId);
        _logger.LogInformation("ProductEmbeddingJob: Starting embedding sync for Variant {ProductVariantId}, Tenant {TenantId}", productVariantId, tenantId);

        try
        {
            await _embeddingService.SyncEmbeddingAsync(tenantId, productVariantId, skipIfExists: false, ct);
            _logger.LogInformation("ProductEmbeddingJob: Completed embedding sync for Variant {ProductVariantId}, Tenant {TenantId}", productVariantId, tenantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ProductEmbeddingJob: Failed to sync embedding for Variant {ProductVariantId}, Tenant {TenantId}", productVariantId, tenantId);
            throw;
        }
    }
}
