using TagerAI.BLL.DTOs.Catalog;
using TagerAI.Common.DTOs.Catalog;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Catalog;

public interface IProductCatalogOrchestrator
{
    Task<GeneralResult<CategoryResponse>> CreateCategoryAsync(Guid tenantId, CreateCategoryRequest request);
    Task<GeneralResult<List<CategoryResponse>>> GetCategoriesAsync(Guid tenantId);
    Task<GeneralResult<CategoryResponse>> UpdateCategoryAsync(Guid tenantId, Guid id, UpdateCategoryRequest request);
    Task<GeneralResult<bool>> DeleteCategoryAsync(Guid tenantId, Guid id);
    Task<GeneralResult<ProductDetailResponse>> CreateProductAsync(Guid tenantId, CreateProductRequest request);
    Task<GeneralResult<PaginatedList<ProductListItemResponse>>> GetProductsAsync(Guid tenantId, ProductQueryParameters query);
    Task<GeneralResult<ProductDetailResponse>> GetProductByIdAsync(Guid tenantId, Guid id);
    Task<GeneralResult<ProductDetailResponse>> UpdateProductAsync(Guid tenantId, Guid id, UpdateProductRequest request);
    Task<GeneralResult<bool>> DeleteProductAsync(Guid tenantId, Guid id);
    Task<GeneralResult<ProductDetailResponse>> DuplicateProductAsync(Guid tenantId, Guid id);
    Task<GeneralResult<VariantResponse>> AddVariantAsync(Guid tenantId, Guid productId, CreateVariantRequest request);
    Task<GeneralResult<VariantResponse>> UpdateVariantAsync(Guid tenantId, Guid variantId, UpdateVariantRequest request);
    Task<GeneralResult<VariantResponse>> ChangeVariantStatusAsync(Guid tenantId, Guid variantId, ChangeVariantStatusRequest request);
    Task<GeneralResult<bool>> DeleteVariantAsync(Guid tenantId, Guid variantId);
    Task<GeneralResult<SizeStockResponse>> AddSizeStockAsync(Guid tenantId, Guid variantId, SizeStockRequest request);
    Task<GeneralResult<SizeStockResponse>> UpdateSizeStockAsync(Guid tenantId, Guid sizeStockId, SizeStockRequest request);
    Task<GeneralResult<bool>> DeleteSizeStockAsync(Guid tenantId, Guid sizeStockId);
}
