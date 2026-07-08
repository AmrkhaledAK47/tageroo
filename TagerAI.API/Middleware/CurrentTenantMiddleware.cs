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
        var userId = context.User.GetUserId();
        var hasUserId = userId != Guid.Empty;


        // Inside a controller action or middleware
        var requestUrl = context.Request.Path + context.Request.QueryString;

        // ✅ Check if it contains "api/webhook"
        if (requestUrl.ToString().Contains("api", StringComparison.OrdinalIgnoreCase))
        {
            // Do your logic here
            Console.WriteLine("Webhook request detected!");
        }


        else if (tenantId.HasValue)
        {
            currentTenantAccessor.SetTenant(
                tenantId.Value,
                hasUserId ? userId : null,
                context.User.GetTenantRole());
        }
        else if (hasUserId)
        {
            currentTenantAccessor.SetUser(userId);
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
