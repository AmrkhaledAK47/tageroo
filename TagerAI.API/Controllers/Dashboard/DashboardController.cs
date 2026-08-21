using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Dashboard;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Dashboard
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET /api/dashboard/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized(GeneralResult<bool>.Fail(
                    Errors.Unauthorized("No tenant context", "NoTenantContext")));
            if (!User.IsViewerOrAbove())
                return Forbid();

            var result = await _dashboardService.GetSummaryAsync(tenantId.Value);
            return Ok(result);
        }

        // GET /api/dashboard/alerts
        [HttpGet("alerts")]
        public async Task<IActionResult> GetAlerts()
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized();
            if (!User.IsViewerOrAbove())
                return Forbid();

            var result = await _dashboardService.GetAlertsAsync(tenantId.Value);
            return Ok(result);
        }

        // GET /api/dashboard/charts
        [HttpGet("charts")]
        public async Task<IActionResult> GetCharts()
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized();
            if (!User.IsViewerOrAbove())
                return Forbid();

            var result = await _dashboardService.GetChartsAsync(tenantId.Value);
            return Ok(result);
        }
    }
}
