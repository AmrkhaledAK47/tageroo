using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Catalog;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Catalog;

[ApiController]
[Authorize]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly IProductCatalogOrchestrator _orchestrator;

    public CategoriesController(IProductCatalogOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(GeneralResult<List<CategoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GeneralResult<List<CategoryResponse>>>> GetCategories()
    {
        var tenantId = User.GetTenantId();
        if (tenantId is null)
        {
            return Unauthorized();
        }

        var response = await _orchestrator.GetCategoriesAsync(tenantId.Value);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(GeneralResult<CategoryResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GeneralResult<CategoryResponse>>> CreateCategory(
        [FromBody] CreateCategoryRequest request)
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

        var response = await _orchestrator.CreateCategoryAsync(tenantId.Value, request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(GeneralResult<CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GeneralResult<CategoryResponse>>> UpdateCategory(
        [FromRoute] Guid id,
        [FromBody] UpdateCategoryRequest request)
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

        var response = await _orchestrator.UpdateCategoryAsync(tenantId.Value, id, request);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GeneralResult<bool>>> DeleteCategory([FromRoute] Guid id)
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

        var response = await _orchestrator.DeleteCategoryAsync(tenantId.Value, id);
        return Ok(response);
    }
}
