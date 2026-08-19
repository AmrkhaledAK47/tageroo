using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Repositories.Catalog;

public class ProductVariantRepository : IProductVariantRepository
{
    private readonly AppDbContext _context;

    public ProductVariantRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductVariant?> GetByIdAsync(Guid tenantId, Guid id)
    {
        return await _context.ProductVariants
            .Include(variant => variant.SizeStocks)
            .FirstOrDefaultAsync(variant => variant.TenantId == tenantId && variant.Id == id);
    }

    public async Task<ProductVariant?> GetByIdWithProductAndCategoryAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        return await _context.ProductVariants
            .Include(variant => variant.Product)
                .ThenInclude(product => product.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(variant => variant.TenantId == tenantId && variant.Id == id, ct);
    }

    public async Task<List<ProductVariant>> GetByProductIdAsync(Guid tenantId, Guid productId)
    {
        return await _context.ProductVariants
            .Where(variant => variant.TenantId == tenantId && variant.ProductId == productId)
            .OrderBy(variant => variant.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(ProductVariant variant)
    {
        await _context.ProductVariants.AddAsync(variant);
    }

    public async Task<Dictionary<Guid, ProductVariant>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default)
    {
        return await _context.ProductVariants
            .Where(v => ids.Contains(v.Id))
            .ToDictionaryAsync(v => v.Id, cancellationToken);
    }

    public async Task SoftDeleteAsync(Guid tenantId, Guid id)
    {
        var variant = await FindTrackedOrStoredAsync(tenantId, id);

        if (variant is null)
        {
            return;
        }

        variant.DeletedAt = DateTimeOffset.UtcNow;
    }

    public async Task SoftDeleteAllForProductAsync(Guid tenantId, Guid productId)
    {
        var variants = await _context.ProductVariants
            .Where(variant => variant.TenantId == tenantId && variant.ProductId == productId)
            .ToListAsync();

        var utcNow = DateTimeOffset.UtcNow;
        foreach (var variant in variants)
        {
            variant.DeletedAt = utcNow;
        }
    }

    public async Task<List<ProductVariant>> GetVariantsWithProductGraphAsync(Guid tenantId, List<Guid> variantIds, CancellationToken ct = default)
    {
        return await _context.ProductVariants
            .Where(v => v.TenantId == tenantId 
                && variantIds.Contains(v.Id) 
                && v.Status == "active" 
                && v.Product.Status == "active")
            .Include(v => v.Product)
                .ThenInclude(p => p.Category)
            .Include(v => v.SizeStocks)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<List<ProductVariant>> GetAllVariantsWithProductGraphAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _context.ProductVariants
            .Where(v => v.TenantId == tenantId)
            .Include(v => v.Product)
                .ThenInclude(p => p.Category)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    private async Task<ProductVariant?> FindTrackedOrStoredAsync(Guid tenantId, Guid id)
    {
        var trackedVariant = _context.ProductVariants.Local
            .FirstOrDefault(variant => variant.TenantId == tenantId && variant.Id == id);

        return trackedVariant ?? await GetByIdWithoutIncludesAsync(tenantId, id);
    }

    private async Task<ProductVariant?> GetByIdWithoutIncludesAsync(Guid tenantId, Guid id)
    {
        return await _context.ProductVariants
            .FirstOrDefaultAsync(variant => variant.TenantId == tenantId && variant.Id == id);
    }
}
