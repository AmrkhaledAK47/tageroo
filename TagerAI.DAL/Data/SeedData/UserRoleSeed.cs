using Microsoft.AspNetCore.Identity;

namespace TagerAI.DAL.Data.SeedData;

public static class UserRoleSeed
{
    public static readonly IdentityUserRole<Guid>[] Data =
    [
        UserRole("platform-admin", "role-platform-admin"),
        UserRole("a-owner", "role-merchant"),
        UserRole("a-agent-1", "role-merchant"),
        UserRole("a-agent-2", "role-merchant"),
        UserRole("a-viewer", "role-merchant"),
        UserRole("b-owner", "role-merchant"),
        UserRole("b-agent", "role-merchant"),
        UserRole("c-owner", "role-merchant")
    ];

    private static IdentityUserRole<Guid> UserRole(string user, string role) => new()
    {
        UserId = SeedIds.Id(user),
        RoleId = SeedIds.Id(role)
    };
}
