using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Catalog;

namespace TagerAI.API.Controllers.Catalog;

[ApiController]
[Authorize]
[Route("api")]
public class SizeStocksController : ControllerBase
{
    private readonly IProductCatalogOrchestrator _orchestrator;

    public SizeStocksController(IProductCatalogOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpPost("variants/{variantId:guid}/sizes")]
    [ProducesResponseType(typeof(SizeStockResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SizeStockResponse>> AddSizeStock(
        [FromRoute] Guid variantId,
        [FromBody] SizeStockRequest request)
    {
        var tenantId = User.GetTenantId();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        var response = await _orchestrator.AddSizeStockAsync(tenantId.Value, variantId, request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPut("sizes/{id:guid}")]
    [ProducesResponseType(typeof(SizeStockResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SizeStockResponse>> UpdateSizeStock(
        [FromRoute] Guid id,
        [FromBody] SizeStockRequest request)
    {
        var tenantId = User.GetTenantId();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        var response = await _orchestrator.UpdateSizeStockAsync(tenantId.Value, id, request);
        return Ok(response);
    }

    [HttpDelete("sizes/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSizeStock([FromRoute] Guid id)
    {
        var tenantId = User.GetTenantId();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        await _orchestrator.DeleteSizeStockAsync(tenantId.Value, id);
        return NoContent();
    }
}
