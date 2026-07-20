using Microsoft.EntityFrameworkCore;
using TagerAI.Common.DTOs.Catalog;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Repositories.Catalog;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(Guid tenantId, Guid id)
    {
        return await _context.Products
            .FirstOrDefaultAsync(product => product.TenantId == tenantId && product.Id == id);
    }

    public async Task<Product?> GetByIdWithVariantsAsync(Guid tenantId, Guid id)
    {
        return await _context.Products
            .Include(product => product.Category)
            .Include(product => product.Variants)
                .ThenInclude(variant => variant.SizeStocks)
            .FirstOrDefaultAsync(product => product.TenantId == tenantId && product.Id == id);
    }

    public async Task<(List<Product> Items, int TotalCount)> GetPagedAsync(Guid tenantId, ProductQueryParameters query)
    {
        var baseQuery = _context.Products
            .Where(product => product.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            baseQuery = baseQuery.Where(product => product.Status == query.Status);
        }

        if (query.CategoryId is not null)
        {
            baseQuery = baseQuery.Where(product => product.CategoryId == query.CategoryId);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            baseQuery = baseQuery.Where(product => product.Name.ToLower().Contains(search));
        }

        var totalCount = await baseQuery.CountAsync();

        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        var skip = (page - 1) * pageSize;

        var pageItems = await baseQuery
            .OrderBy(product => product.Name)
            .Skip(skip)
            .Take(pageSize)
            .Include(product => product.Category)
            .Include(product => product.Variants
                .OrderBy(variant => variant.CreatedAt)
                .Take(1))
            .AsNoTracking()
            .AsSplitQuery()
            .ToListAsync();

        return (pageItems, totalCount);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public async Task<Dictionary<Guid, Product>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);
    }

    public async Task<List<Product>> GetActiveCatalogForTenantAsync(Guid tenantId)
    {
        return await _context.Products
            .Where(product => product.TenantId == tenantId && product.Status == ProductStatuses.Active)
            .Include(product => product.Variants
                .Where(variant => variant.TenantId == tenantId && variant.Status == ProductStatuses.Active))
                .ThenInclude(variant => variant.SizeStocks)
            .OrderBy(product => product.Name)
            .AsNoTracking()
            .AsSplitQuery()
            .ToListAsync();
    }
}
