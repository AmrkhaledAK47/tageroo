using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.FeatureFlags;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Attributes;

/// <summary>
/// Enforces that a specific feature flag is enabled for the current tenant before allowing the action to execute.
/// Returns a 403 Forbidden with a standard API error if the feature is disabled.
/// 
/// Usage example:
/// [RequireFeature(FeatureKeys.AiOrderExtraction)]
/// [HttpPost("extract")]
/// public async Task<IActionResult> ExtractOrder(...) { ... }
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class RequireFeatureAttribute : Attribute, IAsyncActionFilter
{
    private readonly string _featureKey;

    public RequireFeatureAttribute(string featureKey) => _featureKey = featureKey;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var tenantId = context.HttpContext.User.GetTenantId();
        
        // Retrieve standard JSON options to ensure consistent response formatting
        var jsonOptions = context.HttpContext.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;

        if (!tenantId.HasValue)
        {
            context.Result = new JsonResult(
                GeneralResult<bool>.Fail(Errors.Unauthorized("No tenant context available.", "NoTenantContext")),
                jsonOptions)
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        var orchestrator = context.HttpContext.RequestServices.GetRequiredService<IFeatureFlagOrchestrator>();
        var isEnabled = await orchestrator.IsEnabledAsync(tenantId.Value, _featureKey);

        if (!isEnabled)
        {
            context.Result = new JsonResult(
                GeneralResult<bool>.Fail(Errors.Unauthorized("This feature is currently disabled.", ErrorCodes.Feature.FeatureDisabled)),
                jsonOptions)
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        await next();
    }
}
