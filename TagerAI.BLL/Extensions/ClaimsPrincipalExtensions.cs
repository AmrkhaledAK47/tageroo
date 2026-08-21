using System.Security.Claims;
using TagerAI.Common.Constants;

namespace TagerAI.BLL.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var claim = principal.FindFirst(ClaimTypes.NameIdentifier);
        return claim?.Value != null ? Guid.Parse(claim.Value) : Guid.Empty;
    }

    public static Guid? GetTenantId(this ClaimsPrincipal principal)
    {
        var claim = principal.FindFirst("tenant_id");
        return claim?.Value != null ? Guid.Parse(claim.Value) : null;
    }

    public static string? GetTenantRole(this ClaimsPrincipal principal)
    {
        return principal.FindFirst("tenant_role")?.Value;
    }

    public static string? GetPlatformRole(this ClaimsPrincipal principal)
    {
        return principal.FindFirst("platform_role")?.Value;
    }

    public static bool IsAdmin(this ClaimsPrincipal principal)
    {
        return principal.GetPlatformRole() == PlatformRoles.Admin;
    }

    public static bool IsOwner(this ClaimsPrincipal principal)
    {
        return principal.GetTenantRole() == TenantRoles.Owner;
    }

    public static bool IsAgentOrAbove(this ClaimsPrincipal principal)
    {
        var tenantRole = principal.GetTenantRole();
        return tenantRole == TenantRoles.Owner || tenantRole == TenantRoles.Agent;
    }

    public static bool IsViewerOrAbove(this ClaimsPrincipal principal)
    {
        var tenantRole = principal.GetTenantRole();
        return tenantRole == TenantRoles.Owner || tenantRole == TenantRoles.Viewer;
    }

    public static bool HasTenantAccess(this ClaimsPrincipal principal)
    {
        return principal.GetTenantId().HasValue && !string.IsNullOrEmpty(principal.GetTenantRole());
    }
}
