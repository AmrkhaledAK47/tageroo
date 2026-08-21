using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public class ProductVariantSizeStockRepository : IProductVariantSizeStockRepository
{
    private readonly AppDbContext _context;

    public ProductVariantSizeStockRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductVariantSizeStock?> GetByIdAsync(Guid tenantId, Guid id)
    {
        return await _context.ProductVariantSizeStocks
            .FirstOrDefaultAsync(stock => stock.TenantId == tenantId && stock.Id == id);
    }

    public async Task<List<ProductVariantSizeStock>> GetByVariantIdAsync(Guid tenantId, Guid variantId)
    {
        return await _context.ProductVariantSizeStocks
            .Where(stock => stock.TenantId == tenantId && stock.ProductVariantId == variantId)
            .OrderBy(stock => stock.SizeLabel)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<ProductVariantSizeStock?> GetByLabelsAsync(Guid tenantId, string productName, string variantLabel, string sizeLabel)
    {
        return await _context.ProductVariantSizeStocks
            .Include(s => s.ProductVariant)
            .ThenInclude(v => v.Product)
            .FirstOrDefaultAsync(s => s.TenantId == tenantId
                && s.SizeLabel == sizeLabel
                && s.ProductVariant.Product.Name == productName
                && (s.ProductVariant.Color == variantLabel || s.ProductVariant.Sku == variantLabel || (string.IsNullOrWhiteSpace(s.ProductVariant.Color) && string.IsNullOrWhiteSpace(variantLabel))));
    }

    public async Task<bool> SizeLabelExistsAsync(Guid tenantId, Guid variantId, string sizeLabel, Guid? excludeId = null)
    {
        return await _context.ProductVariantSizeStocks
            .AsNoTracking()
            .AnyAsync(stock =>
                stock.TenantId == tenantId &&
                stock.ProductVariantId == variantId &&
                stock.SizeLabel == sizeLabel &&
                (excludeId == null || stock.Id != excludeId));
    }

    public async Task AddAsync(ProductVariantSizeStock sizeStock)
    {
        await _context.ProductVariantSizeStocks.AddAsync(sizeStock);
    }

    public async Task<Dictionary<Guid, ProductVariantSizeStock>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default)
    {
        return await _context.ProductVariantSizeStocks
            .Where(s => ids.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);
    }

    public async Task<Dictionary<Guid, ProductVariantSizeStock>> GetByIdsForUpdateAsync(List<Guid> ids, CancellationToken cancellationToken = default)
    {
        if (ids == null || !ids.Any())
        {
            return new Dictionary<Guid, ProductVariantSizeStock>();
        }

        var placeholders = string.Join(",", ids.Select((_, index) => $"{{{index}}}"));
        var sql = $"SELECT * FROM product_variant_size_stocks WHERE id IN ({placeholders}) FOR UPDATE";

        return await _context.ProductVariantSizeStocks
            .FromSqlRaw(sql, ids.Cast<object>().ToArray())
            .ToDictionaryAsync(s => s.Id, cancellationToken);
    }

    public void Remove(ProductVariantSizeStock sizeStock)
    {
        _context.ProductVariantSizeStocks.Remove(sizeStock);
    }
}
