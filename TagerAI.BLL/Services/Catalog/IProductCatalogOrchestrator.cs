using TagerAI.BLL.DTOs.Catalog;
using TagerAI.Common.DTOs.Catalog;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Catalog;

public interface IProductCatalogOrchestrator
{
    Task<CategoryResponse> CreateCategoryAsync(Guid tenantId, CreateCategoryRequest request);
    Task<List<CategoryResponse>> GetCategoriesAsync(Guid tenantId);
    Task<CategoryResponse> UpdateCategoryAsync(Guid tenantId, Guid id, UpdateCategoryRequest request);
    Task DeleteCategoryAsync(Guid tenantId, Guid id);

    /// <summary>
    /// ///////////////////
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ProductDetailResponse> CreateProductAsync(Guid tenantId, CreateProductRequest request);
    Task<PagedResult<ProductListItemResponse>> GetProductsAsync(Guid tenantId, ProductQueryParameters query);
    Task<ProductDetailResponse> GetProductByIdAsync(Guid tenantId, Guid id);
    Task<ProductDetailResponse> UpdateProductAsync(Guid tenantId, Guid id, UpdateProductRequest request);
    Task DeleteProductAsync(Guid tenantId, Guid id);
    Task<ProductDetailResponse> DuplicateProductAsync(Guid tenantId, Guid id);

    /// <summary>
    /// /////////////////////////
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="productId"></param>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<VariantResponse> AddVariantAsync(Guid tenantId, Guid productId, CreateVariantRequest request);
    Task<VariantResponse> UpdateVariantAsync(Guid tenantId, Guid variantId, UpdateVariantRequest request);
    Task<VariantResponse> ChangeVariantStatusAsync(Guid tenantId, Guid variantId, ChangeVariantStatusRequest request);
    Task DeleteVariantAsync(Guid tenantId, Guid variantId);

    /// <summary>
    /// //////////////  ////////////////
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="variantId"></param>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<SizeStockResponse> AddSizeStockAsync(Guid tenantId, Guid variantId, SizeStockRequest request);
    Task<SizeStockResponse> UpdateSizeStockAsync(Guid tenantId, Guid sizeStockId, SizeStockRequest request);
    Task DeleteSizeStockAsync(Guid tenantId, Guid sizeStockId);
}
