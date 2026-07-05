using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.Services.Tenants;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.DTOs.Tenant;
namespace TagerAI.API.Controllers.Tenant
{
    [ApiController]
    [Route("api/tenants")]
    [Authorize]
    public class TenantController : ControllerBase
    {
        private readonly ITenantService _tenantService;

        public TenantController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyTenants()
        {
            var userId = User.GetUserId();
            var result = await _tenantService.GetUserTenantsAsync(userId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTenant([FromBody] CreateTenantRequestDto dto)
        {
            var userId = User.GetUserId();
            var result = await _tenantService.CreateTenantAsync(userId, dto);
            if (!result.Success)
                return BadRequest(result);
            return Created(string.Empty, result);
        }

        [HttpPost("switch/{tenantId:guid}")]
        public async Task<IActionResult> SwitchTenant(Guid tenantId)
        {
            var userId = User.GetUserId();
            var result = await _tenantService.SwitchTenantAsync(userId, tenantId);
            if (!result.Success)
                return Unauthorized(result);
            return Ok(result);
        }
    }
}
