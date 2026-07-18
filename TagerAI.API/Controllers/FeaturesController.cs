using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using TagerAI.BLL.DTOs.FeatureFlags;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.FeatureFlags;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers;

[ApiController]
[Route("api/features")]
[Authorize]
public class FeaturesController : ControllerBase
{
    private readonly IFeatureFlagOrchestrator _orchestrator;

    public FeaturesController(IFeatureFlagOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(GeneralResult<FeatureFlagsResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GeneralResult<FeatureFlagsResponseDto>>> GetFeatures()
    {
        var tenantId = User.GetTenantId();
        if (tenantId == null)
            return Unauthorized(GeneralResult<bool>.Fail(Errors.Unauthorized("No tenant context available.", "NoTenantContext")));

        var flags = await _orchestrator.GetFlagsForTenantAsync(tenantId.Value);
        var responseDto = new FeatureFlagsResponseDto { Flags = flags };

        return Ok(GeneralResult<FeatureFlagsResponseDto>.Ok(responseDto));
    }

    [HttpPut("{featureKey}")]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<GeneralResult<bool>>> ToggleFeature([FromRoute] string featureKey, [FromBody] ToggleFeatureFlagRequestDto request)
    {
        var tenantId = User.GetTenantId();
        if (tenantId == null)
            return Unauthorized(GeneralResult<bool>.Fail(Errors.Unauthorized("No tenant context available.", "NoTenantContext")));

        // To support standard DTO validation while respecting route parameter precedence,
        // we assert the route key to avoid any mismatches.
        if (request.FeatureKey != featureKey)
        {
            // If the route doesn't match the body, assume the route is truth and let the orchestrator or validator handle invalid keys.
            // But realistically, if the user sends an invalid request, we can just sync them up:
            request.FeatureKey = featureKey;
        }

        var result = await _orchestrator.ToggleAsync(tenantId.Value, featureKey, request.IsEnabled);

        if (!result.Success)
        {
            if (result.Errors.Any(e => e.Code == ErrorCodes.Feature.FeatureDependencyNotMet))
                return BadRequest(result);

            if (result.Errors.Any(e => e.Type == Errors.UnauthorizedType))
                return StatusCode(StatusCodes.Status403Forbidden, result);

            return BadRequest(result);
        }

        return Ok(result);
    }
}
