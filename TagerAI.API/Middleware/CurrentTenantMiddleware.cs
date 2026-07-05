using TagerAI.BLL.Extensions;
using TagerAI.Common.Tenancy;

namespace TagerAI.API.Middleware;

public sealed class CurrentTenantMiddleware
{
    private readonly RequestDelegate _next;

    public CurrentTenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ICurrentTenantAccessor currentTenantAccessor)
    {
        var tenantId = context.User.GetTenantId();

        if (tenantId.HasValue)
        {
            var userId = context.User.GetUserId();
            currentTenantAccessor.SetTenant(
                tenantId.Value,
                userId == Guid.Empty ? null : userId,
                context.User.GetTenantRole());
        }
        else
        {
            currentTenantAccessor.ClearTenant();
        }

        await _next(context);
    }
}

public static class CurrentTenantMiddlewareExtensions
{
    public static IApplicationBuilder UseCurrentTenant(this IApplicationBuilder app)
    {
        return app.UseMiddleware<CurrentTenantMiddleware>();
    }
}
