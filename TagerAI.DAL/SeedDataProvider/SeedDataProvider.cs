using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.Common.Constants;


namespace TagerAI.DAL.SeedDataProvider;

public static class SeedDataProvider
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        var roles = new[] { PlatformRoles.Admin, PlatformRoles.Merchant };

        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = roleName });
            }
        }
    }

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        // Seed Platform Roles
        var platformRoles = new[]
        {
        PlatformRoles.Admin,
        PlatformRoles.Merchant
    };

        foreach (var roleName in platformRoles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>
                {
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                });
            }
        }

        // Seed Tenant Roles
        var tenantRoles = new[]
        {
        TenantRoles.Owner,
        TenantRoles.Agent,
        TenantRoles.Viewer
    };

        foreach (var roleName in tenantRoles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>
                {
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                });
            }
        }
    }
}
