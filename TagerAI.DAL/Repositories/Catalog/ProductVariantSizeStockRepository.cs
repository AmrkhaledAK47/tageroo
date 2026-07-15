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

    public void Remove(ProductVariantSizeStock sizeStock)
    {
        _context.ProductVariantSizeStocks.Remove(sizeStock);
    }
}
