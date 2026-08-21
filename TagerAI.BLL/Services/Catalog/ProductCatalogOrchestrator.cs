using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Exceptions;
using TagerAI.Common.DTOs.Catalog;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;
using TagerAI.DAL.UnitOfWork;
using Hangfire;
using TagerAI.BLL.Jobs.ProductEmbeddingJob;

namespace TagerAI.BLL.Services.Catalog;

public class ProductCatalogOrchestrator : IProductCatalogOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBackgroundJobClient _backgroundJobClient;

    public ProductCatalogOrchestrator(IUnitOfWork unitOfWork, IBackgroundJobClient backgroundJobClient)
    {
        _unitOfWork = unitOfWork;
        _backgroundJobClient = backgroundJobClient;
    }

    public async Task<GeneralResult<CategoryResponse>> CreateCategoryAsync(Guid tenantId, CreateCategoryRequest request)
    {
        await ThrowIfCategoryNameExistsAsync(tenantId, request.Name);

        var category = new Category
        {
            TenantId = tenantId,
            Name = request.Name.Trim()
        };

        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        category.ProductCount = 0;
        return GeneralResult<CategoryResponse>.Ok(MapCategory(category));
    }

    public async Task<GeneralResult<List<CategoryResponse>>> GetCategoriesAsync(Guid tenantId)
    {
        var categories = await _unitOfWork.Categories.GetAllWithProductCountAsync(tenantId);
        return GeneralResult<List<CategoryResponse>>.Ok(categories.Select(MapCategory).ToList());
    }

    public async Task<GeneralResult<CategoryResponse>> UpdateCategoryAsync(Guid tenantId, Guid id, UpdateCategoryRequest request)
    {
        var category = await GetCategoryOrThrowAsync(tenantId, id);
        await ThrowIfCategoryNameExistsAsync(tenantId, request.Name, id);

        category.Name = request.Name.Trim();
        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<CategoryResponse>.Ok(MapCategory(category));
    }

    public async Task<GeneralResult<bool>> DeleteCategoryAsync(Guid tenantId, Guid id)
    {
        await _unitOfWork.Categories.NullifyCategoryOnProductsAsync(tenantId, id);

        var category = await GetCategoryOrThrowAsync(tenantId, id);
        _unitOfWork.Categories.Remove(category);

        await _unitOfWork.SaveChangesAsync();
        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<ProductDetailResponse>> CreateProductAsync(Guid tenantId, CreateProductRequest request)
    {
        EnsureVariantTreeIsValid(request.Variants);
        var category = await GetCategoryIfProvidedOrThrowAsync(tenantId, request.CategoryId);

        var product = new Product
        {
            TenantId = tenantId,
            CategoryId = request.CategoryId,
            Category = category,
            Name = request.Name.Trim(),
            Description = request.Description,
            BasePrice = request.BasePrice,
            Status = request.Status
        };

        foreach (var variantRequest in request.Variants)
        {
            product.Variants.Add(BuildVariant(tenantId, variantRequest));
        }

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        _backgroundJobClient.Enqueue<IProductEmbeddingJob>(job => job.SyncProductEmbeddingsAsync(tenantId, product.Id, CancellationToken.None));

        return GeneralResult<ProductDetailResponse>.Ok(MapProductDetail(product));
    }

    public async Task<GeneralResult<PaginatedList<ProductListItemResponse>>> GetProductsAsync(Guid tenantId, ProductQueryParameters query)
    {
        var (items, totalCount) = await _unitOfWork.Products.GetPagedAsync(tenantId, query);
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        return GeneralResult<PaginatedList<ProductListItemResponse>>.Ok(
            new PaginatedList<ProductListItemResponse>(items.Select(MapProductListItem).ToList(), totalCount, page, pageSize));
    }

    public async Task<GeneralResult<ProductDetailResponse>> GetProductByIdAsync(Guid tenantId, Guid id)
    {
        var product = await GetProductWithVariantsOrThrowAsync(tenantId, id);
        return GeneralResult<ProductDetailResponse>.Ok(MapProductDetail(product));
    }

    public async Task<GeneralResult<ProductDetailResponse>> UpdateProductAsync(Guid tenantId, Guid id, UpdateProductRequest request)
    {
        var product = await GetProductOrThrowAsync(tenantId, id);

        if (product.CategoryId != request.CategoryId)
        {
            await GetCategoryIfProvidedOrThrowAsync(tenantId, request.CategoryId);
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description;
        product.BasePrice = request.BasePrice;
        product.CategoryId = request.CategoryId;
        product.Status = request.Status;

        await _unitOfWork.SaveChangesAsync();

        _backgroundJobClient.Enqueue<IProductEmbeddingJob>(job => job.SyncProductEmbeddingsAsync(tenantId, id, CancellationToken.None));

        var savedProduct = await GetProductWithVariantsOrThrowAsync(tenantId, id);
        return GeneralResult<ProductDetailResponse>.Ok(MapProductDetail(savedProduct));
    }

    public async Task<GeneralResult<bool>> DeleteProductAsync(Guid tenantId, Guid id)
    {
        var product = await GetProductOrThrowAsync(tenantId, id);
        product.DeletedAt = DateTimeOffset.UtcNow;
        await _unitOfWork.ProductVariants.SoftDeleteAllForProductAsync(tenantId, id);

        await _unitOfWork.SaveChangesAsync();
        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<ProductDetailResponse>> DuplicateProductAsync(Guid tenantId, Guid id)
    {
        var source = await GetProductWithVariantsOrThrowAsync(tenantId, id);
        var copy = new Product
        {
            TenantId = tenantId,
            CategoryId = source.CategoryId,
            Category = source.Category,
            Name = $"{source.Name} (Copy)",
            Description = source.Description,
            BasePrice = source.BasePrice,
            // Cloned products are always drafted first; they must be explicitly published.
            Status = ProductStatuses.Draft
        };

        foreach (var sourceVariant in source.Variants.OrderBy(variant => variant.CreatedAt))
        {
            var variantCopy = new ProductVariant
            {
                TenantId = tenantId,
                Sku = null,
                Color = sourceVariant.Color,
                Description = sourceVariant.Description,
                Price = sourceVariant.Price,
                LowStockThreshold = sourceVariant.LowStockThreshold,
                Images = sourceVariant.Images
                                        .Select(img => new VariantImage
                                        {
                                            Url = img.Url,
                                            IsPrimary = img.IsPrimary,
                                            SortOrder = img.SortOrder
                                        })
                                        .ToList(),
                // Cloned variants are inactive until the owning draft product is reviewed and published.
                Status = ProductStatuses.Inactive
            };

            foreach (var sourceStock in sourceVariant.SizeStocks.OrderBy(stock => stock.SizeLabel))
            {
                variantCopy.SizeStocks.Add(new ProductVariantSizeStock
                {
                    TenantId = tenantId,
                    SizeLabel = sourceStock.SizeLabel,
                    StockQuantity = 0
                });
            }

            copy.Variants.Add(variantCopy);
        }

        await _unitOfWork.Products.AddAsync(copy);
        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<ProductDetailResponse>.Ok(MapProductDetail(copy));
    }

    public async Task<GeneralResult<VariantResponse>> AddVariantAsync(Guid tenantId, Guid productId, CreateVariantRequest request)
    {
        EnsureVariantHasSizeStocks(request);
        var product = await GetProductOrThrowAsync(tenantId, productId);
        var variant = BuildVariant(tenantId, request);
        product.Variants.Add(variant);

        await _unitOfWork.SaveChangesAsync();

        _backgroundJobClient.Enqueue<IProductEmbeddingJob>(job => job.SyncVariantEmbeddingAsync(tenantId, variant.Id, CancellationToken.None));

        return GeneralResult<VariantResponse>.Ok(MapVariant(variant));
    }

    public async Task<GeneralResult<VariantResponse>> UpdateVariantAsync(Guid tenantId, Guid variantId, UpdateVariantRequest request)
    {
        var variant = await GetVariantOrThrowAsync(tenantId, variantId);

        variant.Sku = request.Sku;
        variant.Color = request.Color;
        variant.Description = request.Description;
        variant.Price = request.Price;
        variant.LowStockThreshold = request.LowStockThreshold;
        UpdateVariantImages(variant, request.Images);

        await _unitOfWork.SaveChangesAsync();

        _backgroundJobClient.Enqueue<IProductEmbeddingJob>(job => job.SyncVariantEmbeddingAsync(tenantId, variant.Id, CancellationToken.None));

        return GeneralResult<VariantResponse>.Ok(MapVariant(variant));
    }

    public async Task<GeneralResult<VariantResponse>> ChangeVariantStatusAsync(Guid tenantId, Guid variantId, ChangeVariantStatusRequest request)
    {
        var variant = await GetVariantOrThrowAsync(tenantId, variantId);
        variant.Status = request.Status;

        await _unitOfWork.SaveChangesAsync();

        _backgroundJobClient.Enqueue<IProductEmbeddingJob>(job => job.SyncVariantEmbeddingAsync(tenantId, variant.Id, CancellationToken.None));

        return GeneralResult<VariantResponse>.Ok(MapVariant(variant));
    }

    public async Task<GeneralResult<bool>> DeleteVariantAsync(Guid tenantId, Guid variantId)
    {
        var variant = await GetVariantOrThrowAsync(tenantId, variantId);
        var siblings = await _unitOfWork.ProductVariants.GetByProductIdAsync(tenantId, variant.ProductId);

        if (siblings.Count <= 1)
        {
            throw new DomainValidationException("Cannot delete the only variant of a product.");
        }

        await _unitOfWork.ProductVariants.SoftDeleteAsync(tenantId, variantId);
        await _unitOfWork.SaveChangesAsync();
        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<SizeStockResponse>> AddSizeStockAsync(Guid tenantId, Guid variantId, SizeStockRequest request)
    {
        var variant = await GetVariantOrThrowAsync(tenantId, variantId);
        await ThrowIfSizeLabelExistsAsync(tenantId, variantId, request.SizeLabel);

        var sizeStock = BuildSizeStock(tenantId, request);
        variant.SizeStocks.Add(sizeStock);

        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<SizeStockResponse>.Ok(MapSizeStock(sizeStock));
    }

    public async Task<GeneralResult<SizeStockResponse>> UpdateSizeStockAsync(Guid tenantId, Guid sizeStockId, SizeStockRequest request)
    {
        var sizeStock = await GetSizeStockOrThrowAsync(tenantId, sizeStockId);

        if (!string.Equals(sizeStock.SizeLabel, request.SizeLabel, StringComparison.Ordinal))
        {
            await ThrowIfSizeLabelExistsAsync(tenantId, sizeStock.ProductVariantId, request.SizeLabel, sizeStockId);
        }

        sizeStock.SizeLabel = request.SizeLabel;
        sizeStock.StockQuantity = request.StockQuantity;

        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<SizeStockResponse>.Ok(MapSizeStock(sizeStock));
    }

    public async Task<GeneralResult<bool>> DeleteSizeStockAsync(Guid tenantId, Guid sizeStockId)
    {
        var sizeStock = await GetSizeStockOrThrowAsync(tenantId, sizeStockId);
        var siblings = await _unitOfWork.ProductVariantSizeStocks.GetByVariantIdAsync(tenantId, sizeStock.ProductVariantId);

        if (siblings.Count <= 1)
        {
            throw new DomainValidationException("Cannot delete the only size stock row of a variant.");
        }

        _unitOfWork.ProductVariantSizeStocks.Remove(sizeStock);
        await _unitOfWork.SaveChangesAsync();
        return GeneralResult<bool>.Ok(true);
    }

    private async Task<Category> GetCategoryOrThrowAsync(Guid tenantId, Guid id)
    {
        return await _unitOfWork.Categories.GetByIdAsync(tenantId, id)
            ?? throw new NotFoundException($"Category {id} not found for tenant {tenantId}.");
    }

    private async Task<Product> GetProductOrThrowAsync(Guid tenantId, Guid id)
    {
        return await _unitOfWork.Products.GetByIdAsync(tenantId, id)
            ?? throw new NotFoundException($"Product {id} not found for tenant {tenantId}.");
    }

    private async Task<Product> GetProductWithVariantsOrThrowAsync(Guid tenantId, Guid id)
    {
        return await _unitOfWork.Products.GetByIdWithVariantsAsync(tenantId, id)
            ?? throw new NotFoundException($"Product {id} not found for tenant {tenantId}.");
    }

    private async Task<ProductVariant> GetVariantOrThrowAsync(Guid tenantId, Guid id)
    {
        return await _unitOfWork.ProductVariants.GetByIdAsync(tenantId, id)
            ?? throw new NotFoundException($"Product variant {id} not found for tenant {tenantId}.");
    }

    private async Task<ProductVariantSizeStock> GetSizeStockOrThrowAsync(Guid tenantId, Guid id)
    {
        return await _unitOfWork.ProductVariantSizeStocks.GetByIdAsync(tenantId, id)
            ?? throw new NotFoundException($"Size stock {id} not found for tenant {tenantId}.");
    }

    private async Task<Category?> GetCategoryIfProvidedOrThrowAsync(Guid tenantId, Guid? categoryId)
    {
        if (categoryId is null)
        {
            return null;
        }

        return await _unitOfWork.Categories.GetByIdAsync(tenantId, categoryId.Value)
            ?? throw new NotFoundException($"Category {categoryId.Value} not found for tenant {tenantId}.");
    }

    private async Task ThrowIfCategoryNameExistsAsync(Guid tenantId, string name, Guid? excludeId = null)
    {
        if (await _unitOfWork.Categories.NameExistsAsync(tenantId, name.Trim(), excludeId))
        {
            throw new ConflictException($"Category name '{name}' already exists for this tenant.");
        }
    }

    private async Task ThrowIfSizeLabelExistsAsync(Guid tenantId, Guid variantId, string sizeLabel, Guid? excludeId = null)
    {
        if (await _unitOfWork.ProductVariantSizeStocks.SizeLabelExistsAsync(tenantId, variantId, sizeLabel, excludeId))
        {
            throw new ConflictException($"Size label '{sizeLabel}' already exists for this variant.");
        }
    }

    private static void EnsureVariantTreeIsValid(List<CreateVariantRequest> variants)
    {
        if (variants.Count is 0)
        {
            throw new DomainValidationException("Product must have at least one variant.");
        }

        foreach (var variant in variants)
        {
            EnsureVariantHasSizeStocks(variant);
        }
    }

    private static void EnsureVariantHasSizeStocks(CreateVariantRequest variant)
    {
        if (variant.SizeStocks.Count is 0)
        {
            throw new DomainValidationException("Variant must have at least one size stock row.");
        }
    }

    private static ProductVariant BuildVariant(Guid tenantId, CreateVariantRequest request)
    {
        var variant = new ProductVariant
        {
            TenantId = tenantId,
            Sku = request.Sku,
            Color = request.Color,
            Description = request.Description,
            Price = request.Price,
            LowStockThreshold = request.LowStockThreshold,
            Images = request.Images.Select(MapDtoToImage).ToList(),
            Status = ProductStatuses.Active
        };

        foreach (var stockRequest in request.SizeStocks)
        {
            variant.SizeStocks.Add(BuildSizeStock(tenantId, stockRequest));
        }

        return variant;
    }

    private static ProductVariantSizeStock BuildSizeStock(Guid tenantId, SizeStockRequest request)
    {
        return new ProductVariantSizeStock
        {
            TenantId = tenantId,
            SizeLabel = request.SizeLabel,
            StockQuantity = request.StockQuantity
        };
    }

    private static CategoryResponse MapCategory(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            ProductCount = category.ProductCount,
            CreatedAt = category.CreatedAt
        };
    }

    private static ProductListItemResponse MapProductListItem(Product product)
    {
        var firstVariant = product.Variants
            .Where(variant => variant.Status == ProductStatuses.Active && variant.DeletedAt == null)
            .OrderBy(variant => variant.CreatedAt)
            .FirstOrDefault();
        var primaryImageUrl = ResolvePrimaryImageUrl(firstVariant);
        var isShareable = Uri.TryCreate(primaryImageUrl, UriKind.Absolute, out var imageUri) &&
                          imageUri.Scheme == Uri.UriSchemeHttps;

        return new ProductListItemResponse
        {
            Id = product.Id,
            Name = product.Name,
            BasePrice = product.BasePrice,
            Status = product.Status,
            CategoryName = product.Category?.Name,
            PrimaryImageUrl = primaryImageUrl,
            IsShareable = isShareable,
            ShareErrorCode = isShareable ? null : ErrorCodes.Catalog.ProductMessage.ImageRequired,
            UpdatedAt = product.UpdatedAt
        };
    }

    private static ProductDetailResponse MapProductDetail(Product product)
    {
        return new ProductDetailResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            BasePrice = product.BasePrice,
            Status = product.Status,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name,
            Variants = product.Variants.OrderBy(variant => variant.CreatedAt).Select(MapVariant).ToList(),
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    private static VariantResponse MapVariant(ProductVariant variant)
    {
        return new VariantResponse
        {
            Id = variant.Id,
            Sku = variant.Sku,
            Color = variant.Color ?? string.Empty,
            Description = variant.Description,
            Price = variant.Price,
            Status = variant.Status,
            LowStockThreshold = variant.LowStockThreshold,
            Images = variant.Images.Select(MapImageToDto).ToList(),
            SizeStocks = variant.SizeStocks.OrderBy(stock => stock.SizeLabel).Select(MapSizeStock).ToList(),
            CreatedAt = variant.CreatedAt,
            UpdatedAt = variant.UpdatedAt
        };
    }

    private static SizeStockResponse MapSizeStock(ProductVariantSizeStock stock)
    {
        return new SizeStockResponse
        {
            Id = stock.Id,
            SizeLabel = stock.SizeLabel,
            StockQuantity = stock.StockQuantity,
            UpdatedAt = stock.UpdatedAt
        };
    }

    private static string? ResolvePrimaryImageUrl(ProductVariant? variant)
    {
        if (variant is null)
        {
            return null;
        }

        return variant.Images
                   .OrderBy(image => image.SortOrder)
                   .FirstOrDefault(image => image.IsPrimary)?.Url
               ?? variant.Images
                   .OrderBy(image => image.SortOrder)
                   .FirstOrDefault()?.Url;
    }

    /// <summary>
    /// Replaces the variant's image list in-place with the incoming DTO collection.
    /// Synchronous: no I/O is performed — the ValueConverter handles persistence.
    /// </summary>
    private static void UpdateVariantImages(ProductVariant variant, List<VariantImageDto> images)
    {
        variant.Images.Clear();
        variant.Images.AddRange(images.Select(MapDtoToImage));
    }

    private static VariantImage MapDtoToImage(VariantImageDto dto) =>
        new()
        {
            Url = dto.Url,
            IsPrimary = dto.IsPrimary,
            SortOrder = dto.SortOrder
        };

    private static VariantImageDto MapImageToDto(VariantImage image) =>
        new(image.Url, image.IsPrimary, image.SortOrder);
}
