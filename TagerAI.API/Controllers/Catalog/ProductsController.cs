using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Services.Catalog;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Catalog;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    private (Guid? TenantId, Guid? UserId, string? Role) ExtractClaims()
    {
        var tenantIdClaim = User.FindFirst("tenant_id")?.Value ?? User.FindFirst("TenantId")?.Value;
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

        Guid? tenantId = Guid.TryParse(tenantIdClaim, out var t) ? t : null;
        Guid? userId = Guid.TryParse(userIdClaim, out var u) ? u : null;

        return (tenantId, userId, roleClaim);
    }

    [HttpGet("categories")]
    [ProducesResponseType(typeof(GeneralResult<List<CategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories()
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _productService.GetCategoriesAsync(tenantId.Value);
        return Ok(result);
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(GeneralResult<PaginatedList<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchProducts([FromQuery] string? search, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _productService.SearchProductsAsync(tenantId.Value, search, pageNumber, pageSize);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GeneralResult<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProduct(Guid id)
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _productService.GetProductByIdAsync(id, tenantId.Value);
        if (!result.Success) return NotFound(result);

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(GeneralResult<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
    {
        var (tenantId, userId, _) = ExtractClaims();
        if (tenantId == null || userId == null) return Unauthorized();

        var result = await _productService.CreateProductAsync(dto, tenantId.Value, userId.Value);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] CreateProductDto dto)
    {
        var (tenantId, userId, _) = ExtractClaims();
        if (tenantId == null || userId == null) return Unauthorized();

        var result = await _productService.UpdateProductAsync(id, dto, tenantId.Value, userId.Value);
        if (!result.Success) return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _productService.DeleteProductAsync(id, tenantId.Value);
        if (!result.Success) return BadRequest(result);

        return Ok(result);
    }

    // ── Variants ──────────────────────────────────────────────────────────────
    [HttpPost("variants")]
    [ProducesResponseType(typeof(GeneralResult<ProductVariantDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddVariant([FromBody] CreateProductVariantDto dto)
    {
        var (tenantId, userId, _) = ExtractClaims();
        if (tenantId == null || userId == null) return Unauthorized();

        var result = await _productService.AddVariantAsync(dto, tenantId.Value, userId.Value);
        if (!result.Success) return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("variants/{variantId:guid}")]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteVariant(Guid variantId)
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _productService.DeleteVariantAsync(variantId, tenantId.Value);
        if (!result.Success) return BadRequest(result);

        return Ok(result);
    }

    // ── Sizes ─────────────────────────────────────────────────────────────────
    [HttpPost("variants/sizes")]
    [ProducesResponseType(typeof(GeneralResult<ProductVariantSizeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddSize([FromBody] CreateProductVariantSizeDto dto)
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _productService.AddSizeAsync(dto, tenantId.Value);
        if (!result.Success) return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("variants/sizes/{sizeId:guid}")]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteSize(Guid sizeId)
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _productService.DeleteSizeAsync(sizeId, tenantId.Value);
        if (!result.Success) return BadRequest(result);

        return Ok(result);
    }
}

