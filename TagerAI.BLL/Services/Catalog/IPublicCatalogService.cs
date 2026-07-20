using TagerAI.BLL.DTOs.Catalog;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Catalog;

public interface IPublicCatalogService
{
    Task<GeneralResult<PublicProductDto>> GetProductAsync(
        string tenantSlug,
        Guid productId,
        CancellationToken cancellationToken = default);
}
