using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Catalog;

namespace TagerAI.API.Controllers.Catalog;

[ApiController]
[Authorize]
[Route("api")]
public class ProductVariantsController : ControllerBase
{
    private readonly IProductCatalogOrchestrator _orchestrator;

    public ProductVariantsController(IProductCatalogOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpPost("products/{productId:guid}/variants")]
    [ProducesResponseType(typeof(VariantResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VariantResponse>> AddVariant(
        [FromRoute] Guid productId,
        [FromBody] CreateVariantRequest request)
    {
        var tenantId = GetTenantIdForWrite();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        var response = await _orchestrator.AddVariantAsync(tenantId.Value, productId, request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPut("variants/{id:guid}")]
    [ProducesResponseType(typeof(VariantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VariantResponse>> UpdateVariant(
        [FromRoute] Guid id,
        [FromBody] UpdateVariantRequest request)
    {
        var tenantId = GetTenantIdForWrite();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        var response = await _orchestrator.UpdateVariantAsync(tenantId.Value, id, request);
        return Ok(response);
    }

    [HttpPatch("variants/{id:guid}/status")]
    [ProducesResponseType(typeof(VariantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VariantResponse>> ChangeVariantStatus(
        [FromRoute] Guid id,
        [FromBody] ChangeVariantStatusRequest request)
    {
        var tenantId = GetTenantIdForWrite();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        var response = await _orchestrator.ChangeVariantStatusAsync(tenantId.Value, id, request);
        return Ok(response);
    }

    [HttpDelete("variants/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteVariant([FromRoute] Guid id)
    {
        var tenantId = GetTenantIdForWrite();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        await _orchestrator.DeleteVariantAsync(tenantId.Value, id);
        return NoContent();
    }

    private Guid? GetTenantIdForWrite()
    {
        return User.GetTenantId();
    }
}
