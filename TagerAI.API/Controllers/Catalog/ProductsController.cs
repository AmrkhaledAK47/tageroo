using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Catalog;
using TagerAI.Common.DTOs.Catalog;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Catalog;

[ApiController]
[Authorize]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductCatalogOrchestrator _orchestrator;

    public ProductsController(IProductCatalogOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductListItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<ProductListItemResponse>>> GetProducts(
        [FromQuery] ProductQueryParameters query)
    {
        var tenantId = User.GetTenantId();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        var response = await _orchestrator.GetProductsAsync(tenantId.Value, query);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProductDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailResponse>> GetProduct([FromRoute] Guid id)
    {
        var tenantId = User.GetTenantId();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        var response = await _orchestrator.GetProductByIdAsync(tenantId.Value, id);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailResponse>> CreateProduct(
        [FromBody] CreateProductRequest request)
    {
        var tenantId = GetTenantIdOrUnauthorized();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        var response = await _orchestrator.CreateProductAsync(tenantId.Value, request);
        return CreatedAtAction(nameof(GetProduct), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProductDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailResponse>> UpdateProduct(
        [FromRoute] Guid id,
        [FromBody] UpdateProductRequest request)
    {
        var tenantId = GetTenantIdOrUnauthorized();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        var response = await _orchestrator.UpdateProductAsync(tenantId.Value, id, request);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct([FromRoute] Guid id)
    {
        var tenantId = GetTenantIdOrUnauthorized();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        await _orchestrator.DeleteProductAsync(tenantId.Value, id);
        return NoContent();
    }

    [HttpPost("{id:guid}/duplicate")]
    [ProducesResponseType(typeof(ProductDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailResponse>> DuplicateProduct([FromRoute] Guid id)
    {
        var tenantId = GetTenantIdOrUnauthorized();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        var response = await _orchestrator.DuplicateProductAsync(tenantId.Value, id);
        return CreatedAtAction(nameof(GetProduct), new { id = response.Id }, response);
    }

    private Guid? GetTenantIdOrUnauthorized()
    {
        return User.GetTenantId();
    }
}
