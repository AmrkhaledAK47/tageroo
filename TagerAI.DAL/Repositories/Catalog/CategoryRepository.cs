using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetByIdAsync(Guid tenantId, Guid id)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(category => category.TenantId == tenantId && category.Id == id);
    }

    public async Task<List<Category>> GetAllWithProductCountAsync(Guid tenantId)
    {
        var categories = await _context.Categories
            .Where(category => category.TenantId == tenantId)
            .OrderBy(category => category.Name)
            .AsNoTracking()
            .ToListAsync();

        if (categories.Count is 0)
        {
            return [];
        }

        var productCounts = await _context.Products
            .Where(product => product.TenantId == tenantId && product.CategoryId != null)
            .GroupBy(product => product.CategoryId!.Value)
            .Select(group => new { CategoryId = group.Key, Count = group.Count() })
            .AsNoTracking()
            .ToDictionaryAsync(item => item.CategoryId, item => item.Count);

        foreach (var category in categories)
        {
            category.ProductCount = productCounts.GetValueOrDefault(category.Id);
        }

        return categories;
    }

    public async Task<bool> NameExistsAsync(Guid tenantId, string name, Guid? excludeId = null)
    {
        return await _context.Categories
            .AsNoTracking()
            .AnyAsync(category =>
                category.TenantId == tenantId &&
                category.Name == name &&
                (excludeId == null || category.Id != excludeId));
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    public async Task<int> CountReferencingProductsAsync(Guid tenantId, Guid categoryId)
    {
        return await _context.Products
            .AsNoTracking()
            .CountAsync(product => product.TenantId == tenantId && product.CategoryId == categoryId);
    }

    public async Task NullifyCategoryOnProductsAsync(Guid tenantId, Guid categoryId)
    {
        var referencingProducts = await _context.Products
            .Where(product => product.TenantId == tenantId && product.CategoryId == categoryId)
            .ToListAsync();

        foreach (var product in referencingProducts)
        {
            product.CategoryId = null;
        }
    }

    public void Remove(Category category)
    {
        _context.Categories.Remove(category);
    }
}
