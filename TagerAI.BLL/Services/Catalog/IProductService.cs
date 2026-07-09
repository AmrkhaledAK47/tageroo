using TagerAI.BLL.DTOs.Catalog;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Catalog;

public interface IProductService
{
    // Categories
    Task<GeneralResult<List<CategoryDto>>> GetCategoriesAsync(Guid tenantId);

    // Search products specifically built for the UI Autocomplete with hierarchical child inclusions
    Task<GeneralResult<PaginatedList<ProductDto>>> SearchProductsAsync(Guid tenantId, string? search, int pageNumber = 1, int pageSize = 50);

    // Standard CRUD
    Task<GeneralResult<ProductDto>> GetProductByIdAsync(Guid productId, Guid tenantId);
    Task<GeneralResult<Guid>> CreateProductAsync(CreateProductDto dto, Guid tenantId, Guid userId);
    Task<GeneralResult<bool>> UpdateProductAsync(Guid productId, CreateProductDto dto, Guid tenantId, Guid userId);
    Task<GeneralResult<bool>> DeleteProductAsync(Guid productId, Guid tenantId);

    // Variant CRUD
    Task<GeneralResult<ProductVariantDto>> AddVariantAsync(CreateProductVariantDto dto, Guid tenantId, Guid userId);
    Task<GeneralResult<bool>> DeleteVariantAsync(Guid variantId, Guid tenantId);

    // Size CRUD
    Task<GeneralResult<ProductVariantSizeDto>> AddSizeAsync(CreateProductVariantSizeDto dto, Guid tenantId);
    Task<GeneralResult<bool>> DeleteSizeAsync(Guid sizeId, Guid tenantId);
}
