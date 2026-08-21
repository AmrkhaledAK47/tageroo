using Microsoft.Extensions.Options;
using TagerAI.BLL.Exceptions;
using TagerAI.BLL.Settings;
using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Catalog;

public sealed class ProductMessageSnapshotFactory : IProductMessageSnapshotFactory
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StorefrontSettings _settings;

    public ProductMessageSnapshotFactory(IUnitOfWork unitOfWork, IOptions<StorefrontSettings> options)
    {
        _unitOfWork = unitOfWork;
        _settings = options.Value;
    }

    public async Task<IReadOnlyList<MessageProductAttachment>> CreateAsync(
        Guid tenantId,
        Guid messageId,
        IReadOnlyList<Guid> productIds,
        CancellationToken cancellationToken = default)
    {
        if (productIds.Count == 0)
        {
            return [];
        }

        var products = await _unitOfWork.Products.GetShareableByIdsAsync(
            tenantId,
            productIds,
            cancellationToken);
        var byId = products.ToDictionary(product => product.Id);
        var snapshots = new List<MessageProductAttachment>(productIds.Count);

        for (var index = 0; index < productIds.Count; index++)
        {
            if (!byId.TryGetValue(productIds[index], out var product))
            {
                throw new ProductMessageValidationException(
                    ErrorCodes.Catalog.ProductMessage.NotShareable,
                    "One or more selected products are unavailable.");
            }

            var firstVariant = product.Variants
                .OrderBy(variant => variant.CreatedAt)
                .FirstOrDefault();
            var imageUrl = firstVariant?.Images
                .OrderByDescending(image => image.IsPrimary)
                .ThenBy(image => image.SortOrder)
                .Select(image => image.Url)
                .FirstOrDefault(IsPublicHttpsUrl);

            if (imageUrl is null)
            {
                throw new ProductMessageValidationException(
                    ErrorCodes.Catalog.ProductMessage.ImageRequired,
                    $"Product '{product.Name}' needs a public HTTPS image before it can be shared.");
            }

            var productUrl = $"{_settings.BaseUrl.TrimEnd('/')}/store/{Uri.EscapeDataString(product.Tenant.Slug)}/products/{product.Id:D}";
            snapshots.Add(new MessageProductAttachment
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                MessageId = messageId,
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.BasePrice,
                CurrencyCode = _settings.CurrencyCode,
                ImageUrl = imageUrl,
                ProductUrl = productUrl,
                SortOrder = index
            });
        }

        return snapshots;
    }

    internal static bool IsPublicHttpsUrl(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps;
}
