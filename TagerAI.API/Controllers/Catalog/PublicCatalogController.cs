using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Services.Catalog;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Catalog;

[ApiController]
[AllowAnonymous]
[Route("api/public/stores/{tenantSlug}/products")]
public sealed class PublicCatalogController : ControllerBase
{
    private readonly IPublicCatalogService _service;

    public PublicCatalogController(IPublicCatalogService service)
    {
        _service = service;
    }

    [HttpGet("{productId:guid}")]
    [ProducesResponseType(typeof(GeneralResult<PublicProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(GeneralResult<PublicProductDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct(
        string tenantSlug,
        Guid productId,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetProductAsync(tenantSlug, productId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
