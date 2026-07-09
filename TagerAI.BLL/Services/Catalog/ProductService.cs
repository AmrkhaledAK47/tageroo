using Microsoft.EntityFrameworkCore;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.BLL.Services.Catalog;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    // ── Categories ──────────────────────────────────────────────────────────────
    public async Task<GeneralResult<List<CategoryDto>>> GetCategoriesAsync(Guid tenantId)
    {
        var categories = await _context.Categories
            .Where(c => c.TenantId == tenantId)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto { Id = c.Id, Name = c.Name })
            .ToListAsync();

        return GeneralResult<List<CategoryDto>>.Ok(categories);
    }

    // ── Products ────────────────────────────────────────────────────────────────
    public async Task<GeneralResult<PaginatedList<ProductDto>>> SearchProductsAsync(Guid tenantId, string? search, int pageNumber = 1, int pageSize = 50)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Variants)
                .ThenInclude(v => v.SizeStocks)
            .Where(p => p.TenantId == tenantId && p.DeletedAt == null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(s) ||
                                     p.Variants.Any(v => v.Color != null && v.Color.ToLower().Contains(s) ||
                                                         v.Sku != null && v.Sku.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync();

        var products = await query
            .OrderBy(p => p.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : null,
                Description = p.Description,
                BasePrice = p.BasePrice,
                Status = p.Status,
                Variants = p.Variants.Where(v => v.DeletedAt == null).Select(v => new ProductVariantDto
                {
                    Id = v.Id,
                    ProductId = v.ProductId,
                    Sku = v.Sku,
                    Color = v.Color,
                    Description = v.Description,
                    Price = v.Price,
                    Status = v.Status,
                    Sizes = v.SizeStocks.Select(s => new ProductVariantSizeDto
                    {
                        Id = s.Id,
                        ProductVariantId = s.ProductVariantId,
                        SizeLabel = s.SizeLabel,
                        StockQuantity = s.StockQuantity
                    }).ToList()
                }).ToList()
            })
            .ToListAsync();

        return GeneralResult<PaginatedList<ProductDto>>.Ok(new PaginatedList<ProductDto>(products, totalCount, pageNumber, pageSize));
    }

    public async Task<GeneralResult<ProductDto>> GetProductByIdAsync(Guid productId, Guid tenantId)
    {
        var p = await _context.Products
            .Include(x => x.Category)
            .Include(x => x.Variants)
                .ThenInclude(x => x.SizeStocks)
            .FirstOrDefaultAsync(x => x.Id == productId && x.TenantId == tenantId && x.DeletedAt == null);

        if (p == null) return GeneralResult<ProductDto>.Fail(Errors.NotFound("Product not found.", "ProductNotFound"));

        var dto = new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name,
            Description = p.Description,
            BasePrice = p.BasePrice,
            Status = p.Status,
            Variants = p.Variants.Where(v => v.DeletedAt == null).Select(v => new ProductVariantDto
            {
                Id = v.Id,
                ProductId = v.ProductId,
                Sku = v.Sku,
                Color = v.Color,
                Description = v.Description,
                Price = v.Price,
                Status = v.Status,
                Sizes = v.SizeStocks.Select(s => new ProductVariantSizeDto
                {
                    Id = s.Id,
                    ProductVariantId = s.ProductVariantId,
                    SizeLabel = s.SizeLabel,
                    StockQuantity = s.StockQuantity
                }).ToList()
            }).ToList()
        };

        return GeneralResult<ProductDto>.Ok(dto);
    }

    public async Task<GeneralResult<Guid>> CreateProductAsync(CreateProductDto dto, Guid tenantId, Guid userId)
    {
        // Validate CategoryId belongs to this tenant if provided
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId.Value && c.TenantId == tenantId);
            if (!categoryExists)
                return GeneralResult<Guid>.Fail(Errors.NotFound("Category not found.", "CategoryNotFound"));
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Description = dto.Description,
            BasePrice = dto.BasePrice,
            Status = string.IsNullOrWhiteSpace(dto.Status) ? ProductStatuses.Active : dto.Status,
            CreatedBy = userId,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return GeneralResult<Guid>.Ok(product.Id);
    }

    public async Task<GeneralResult<bool>> UpdateProductAsync(Guid productId, CreateProductDto dto, Guid tenantId, Guid userId)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId && p.TenantId == tenantId && p.DeletedAt == null);

        if (product == null) return GeneralResult<bool>.Fail(Errors.NotFound("Product not found.", "ProductNotFound"));

        // Validate CategoryId belongs to this tenant if provided
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId.Value && c.TenantId == tenantId);
            if (!categoryExists)
                return GeneralResult<bool>.Fail(Errors.NotFound("Category not found.", "CategoryNotFound"));
        }

        product.Name = dto.Name;
        product.CategoryId = dto.CategoryId;
        product.Description = dto.Description;
        product.BasePrice = dto.BasePrice;
        if (!string.IsNullOrWhiteSpace(dto.Status)) product.Status = dto.Status;
        product.UpdatedBy = userId;
        product.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Products.Update(product);
        await _context.SaveChangesAsync();

        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<bool>> DeleteProductAsync(Guid productId, Guid tenantId)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId && p.TenantId == tenantId && p.DeletedAt == null);

        if (product == null) return GeneralResult<bool>.Fail(Errors.NotFound("Product not found.", "ProductNotFound"));

        product.DeletedAt = DateTimeOffset.UtcNow;
        _context.Products.Update(product);
        await _context.SaveChangesAsync();

        return GeneralResult<bool>.Ok(true);
    }

    // ── Variants ──────────────────────────────────────────────────────────────
    public async Task<GeneralResult<ProductVariantDto>> AddVariantAsync(CreateProductVariantDto dto, Guid tenantId, Guid userId)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId && p.TenantId == tenantId && p.DeletedAt == null);
        if (product == null) return GeneralResult<ProductVariantDto>.Fail(Errors.NotFound("Product not found.", "ProductNotFound"));

        var variant = new ProductVariant
        {
            Id = Guid.NewGuid(),
            ProductId = dto.ProductId,
            TenantId = tenantId,
            Sku = dto.Sku,
            Color = dto.Color,
            Description = dto.Description,
            Price = dto.Price,
            Status = string.IsNullOrWhiteSpace(dto.Status) ? ProductStatuses.Active : dto.Status,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _context.ProductVariants.AddAsync(variant);
        await _context.SaveChangesAsync();

        var result = new ProductVariantDto
        {
            Id = variant.Id,
            ProductId = variant.ProductId,
            Sku = variant.Sku,
            Color = variant.Color,
            Description = variant.Description,
            Price = variant.Price,
            Status = variant.Status,
            Sizes = new()
        };

        return GeneralResult<ProductVariantDto>.Ok(result);
    }

    public async Task<GeneralResult<bool>> DeleteVariantAsync(Guid variantId, Guid tenantId)
    {
        var variant = await _context.ProductVariants.FirstOrDefaultAsync(v => v.Id == variantId && v.TenantId == tenantId && v.DeletedAt == null);
        if (variant == null) return GeneralResult<bool>.Fail(Errors.NotFound("Variant not found.", "VariantNotFound"));

        variant.DeletedAt = DateTimeOffset.UtcNow;
        _context.ProductVariants.Update(variant);
        await _context.SaveChangesAsync();

        return GeneralResult<bool>.Ok(true);
    }

    // ── Sizes ─────────────────────────────────────────────────────────────────
    public async Task<GeneralResult<ProductVariantSizeDto>> AddSizeAsync(CreateProductVariantSizeDto dto, Guid tenantId)
    {
        var variant = await _context.ProductVariants.FirstOrDefaultAsync(v => v.Id == dto.ProductVariantId && v.TenantId == tenantId && v.DeletedAt == null);
        if (variant == null) return GeneralResult<ProductVariantSizeDto>.Fail(Errors.NotFound("Variant not found.", "VariantNotFound"));

        var size = new ProductVariantSizeStock
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ProductVariantId = dto.ProductVariantId,
            SizeLabel = dto.SizeLabel,
            StockQuantity = dto.StockQuantity,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _context.ProductVariantSizeStocks.AddAsync(size);
        await _context.SaveChangesAsync();

        var result = new ProductVariantSizeDto
        {
            Id = size.Id,
            ProductVariantId = size.ProductVariantId,
            SizeLabel = size.SizeLabel,
            StockQuantity = size.StockQuantity
        };

        return GeneralResult<ProductVariantSizeDto>.Ok(result);
    }

    public async Task<GeneralResult<bool>> DeleteSizeAsync(Guid sizeId, Guid tenantId)
    {
        var size = await _context.ProductVariantSizeStocks
            .Include(s => s.ProductVariant)
            .FirstOrDefaultAsync(s => s.Id == sizeId && s.ProductVariant.TenantId == tenantId);
        if (size == null) return GeneralResult<bool>.Fail(Errors.NotFound("Size not found.", "SizeNotFound"));

        _context.ProductVariantSizeStocks.Remove(size);
        await _context.SaveChangesAsync();

        return GeneralResult<bool>.Ok(true);
    }
}
