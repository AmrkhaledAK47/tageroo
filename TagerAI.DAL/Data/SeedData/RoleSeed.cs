using Microsoft.AspNetCore.Identity;
using TagerAI.Common.Constants;

namespace TagerAI.DAL.Data.SeedData;

public static class RoleSeed
{
    public static readonly IdentityRole<Guid>[] Data =
    [
        Role("role-platform-admin", PlatformRoles.Admin),
        Role("role-merchant", PlatformRoles.Merchant),
        Role("role-tenant-owner", TenantRoles.Owner),
        Role("role-tenant-agent", TenantRoles.Agent),
        Role("role-tenant-viewer", TenantRoles.Viewer)
    ];

    private static IdentityRole<Guid> Role(string id, string name) => new()
    {
        Id = SeedIds.Id(id),
        Name = name,
        NormalizedName = name.ToUpperInvariant(),
        ConcurrencyStamp = SeedIds.Id(id + "-stamp").ToString()
    };
}
