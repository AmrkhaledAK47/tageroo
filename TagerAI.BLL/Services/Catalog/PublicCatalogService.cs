using Microsoft.Extensions.Options;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Settings;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Catalog;

public sealed class PublicCatalogService : IPublicCatalogService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StorefrontSettings _settings;

    public PublicCatalogService(IUnitOfWork unitOfWork, IOptions<StorefrontSettings> options)
    {
        _unitOfWork = unitOfWork;
        _settings = options.Value;
    }

    public async Task<GeneralResult<PublicProductDto>> GetProductAsync(
        string tenantSlug,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetPublicProductAsync(
            tenantSlug,
            productId,
            cancellationToken);
        var firstVariant = product?.Variants
            .OrderBy(variant => variant.CreatedAt)
            .FirstOrDefault();
        var imageUrl = firstVariant?.Images
            .OrderByDescending(image => image.IsPrimary)
            .ThenBy(image => image.SortOrder)
            .Select(image => image.Url)
            .FirstOrDefault(ProductMessageSnapshotFactory.IsPublicHttpsUrl);

        if (product is null || imageUrl is null)
        {
            return GeneralResult<PublicProductDto>.Fail(
                Errors.NotFound(
                    "Product was not found.",
                    ErrorCodes.Catalog.ProductMessage.PublicProductNotFound));
        }

        return GeneralResult<PublicProductDto>.Ok(new PublicProductDto
        {
            Id = product.Id,
            StoreSlug = product.Tenant.Slug,
            StoreName = product.Tenant.StoreName,
            Name = product.Name,
            Description = product.Description,
            Price = product.BasePrice,
            CurrencyCode = _settings.CurrencyCode,
            ImageUrl = imageUrl
        });
    }
}
