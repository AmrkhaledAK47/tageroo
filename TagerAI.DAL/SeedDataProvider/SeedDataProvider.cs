using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.Common.Constants;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.Models.Tenancy.Enums;


namespace TagerAI.DAL.SeedDataProvider;

public static class SeedDataProvider
{
    private const string ProtectedTokenPrefix = "v1.";

    private static readonly Guid AdminTenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid AdminTenantUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid AdminTenantMembershipId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid AdminTenantInstagramChannelId1 = Guid.Parse("44444444-4444-4444-4444-444444441111");
    private static readonly Guid AdminTenantInstagramChannelId2 = Guid.Parse("44444444-4444-4444-4444-444444442222");


    private const string AdminTenantSlug = "admin-tenant";
    private const string AdminTenantName = "admin-tenant";
    private const string AdminTenantEmail = "admin-tenant@example.com";
    private const string AdminTenantPassword = "Admin1234";

    //public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    //{
    //    var roles = new[] { PlatformRoles.Admin, PlatformRoles.Merchant };

    //    foreach (var roleName in roles)
    //    {
    //        if (!await roleManager.RoleExistsAsync(roleName))
    //        {
    //            await roleManager.CreateAsync(new IdentityRole<Guid> { Name = roleName });
    //        }
    //    }
    //}

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var currentTenantAccessor = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();

        using var tenantFilterSuppression = currentTenantAccessor.SuppressTenantFilter();

        //// Seed Platform Roles
        //var platformRoles = new[]
        //{
        //PlatformRoles.Admin,
        //PlatformRoles.Merchant
        //};

        //foreach (var roleName in platformRoles)
        //{
        //    if (!await roleManager.RoleExistsAsync(roleName))
        //    {
        //        await roleManager.CreateAsync(new IdentityRole<Guid>
        //        {
        //            Name = roleName,
        //            NormalizedName = roleName.ToUpperInvariant()
        //        });
        //    }
        //}

        // Seed Tenant Roles
        var tenantRoles = new[]
        {
            PlatformRoles.Admin,
            PlatformRoles.Merchant,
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

        await SeedAdminTenantAsync(dbContext, userManager, currentTenantAccessor);
    }

    private static async Task SeedAdminTenantAsync(
        AppDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        ICurrentTenantAccessor currentTenantAccessor)
    {
        var now = DateTimeOffset.UtcNow;

        var user = await userManager.FindByEmailAsync(AdminTenantEmail);

        if (user is null)
        {
            user = new ApplicationUser
            {
                Id = AdminTenantUserId,
                Name = AdminTenantName,
                UserName = AdminTenantEmail,
                NormalizedUserName = AdminTenantEmail.ToUpperInvariant(),
                Email = AdminTenantEmail,
                NormalizedEmail = AdminTenantEmail.ToUpperInvariant(),
                EmailConfirmed = true,  
                CreatedAt = now,
                UpdatedAt = now
            };

            var createUserResult = await userManager.CreateAsync(user, AdminTenantPassword);

            if (!createUserResult.Succeeded)
            {
                var errors = string.Join(", ", createUserResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Failed to seed admin-tenant user: {errors}");
            }
        }

        using var adminTenantContext = currentTenantAccessor.UseTenant(AdminTenantId, user.Id, TenantRoles.Owner);

        if (!await userManager.IsInRoleAsync(user, PlatformRoles.Merchant))
        {
            var addRoleResult = await userManager.AddToRoleAsync(user, PlatformRoles.Merchant);

            if (!addRoleResult.Succeeded)
            {
                var errors = string.Join(", ", addRoleResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Failed to assign admin-tenant user role: {errors}");
            }
        }

        var tenantExists = await dbContext.Tenants.AnyAsync(tenant => tenant.Id == AdminTenantId);

        if (!tenantExists)
        {
            dbContext.Tenants.Add(new Tenant
            {
                Id = AdminTenantId,
                StoreName = AdminTenantName,
                Slug = AdminTenantSlug,
                Status = TenantStatuses.Active,
                CreatedAt = now,
                UpdatedAt = now,
                CreatedBy = user.Id,
                UpdatedBy = user.Id
            });
        }

        var membershipExists = await dbContext.TenantMemberships
            .AnyAsync(membership => membership.TenantId == AdminTenantId && membership.UserId == user.Id);

        if (!membershipExists)
        {
            dbContext.TenantMemberships.Add(new TenantMembership
            {
                Id = AdminTenantMembershipId,
                TenantId = AdminTenantId,
                UserId = user.Id,
                Role = TenantRoles.Owner,
                Status = MembershipStatuses.Active,
                CreatedAt = now,
                UpdatedAt = now,
                CreatedBy = user.Id,
                UpdatedBy = user.Id
            });
        }

        await SeedInstagramChannelAsync(
            dbContext,
            AdminTenantInstagramChannelId1,
            AdminTenantId,
            "17841470838562353",
            "v1.g/ty73ecL1Yso4DaiaZcF8Q3nUKvPVvWj9aoOjL8Jv6TNx4umFI0Rtcm1lkQXkbD3t5Px1ABWnW7zEP9XsdCTrUEXm/6A1kfSEsp4D+hD/xvQHwVxH9muQ1pJ/uPzQJThv7iq9ElsmO31wDNj7+El/a16+vq9/nqLwk8FCSFQQpqaqYBhR7Gd4FVN663HGamK00bo8gTVlH4VnahCfh+rshMmiTir5TSJsRVBzffvL2pVZq8KfDurUtnqnblIgWDxqAPGBcsgkiLlCMOiB08g9C0qQX4",
            user.Id,
            now);

        await SeedInstagramChannelAsync(
            dbContext,
            AdminTenantInstagramChannelId2,
            AdminTenantId,
            "INSTAGRAM_BUSINESS_ACCOUNT_ID_PLACEHOLDER_2",
            "INSTAGRAM_CHANNEL_ACCESS_TOKEN_PLACEHOLDER_2",
            user.Id,
            now);


        await dbContext.SaveChangesAsync();
    }

    private static async Task SeedInstagramChannelAsync(
        AppDbContext dbContext,
        Guid channelId,
        Guid tenantId,
        string externalAccountId,
        string accessToken,
        Guid userId,
        DateTimeOffset now)
    {
        var channel = await dbContext.Channels
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(channel => channel.Id == channelId);

        if (channel is not null)
        {
            if (accessToken.StartsWith(ProtectedTokenPrefix, StringComparison.Ordinal)
                && !channel.AccessToken.StartsWith(ProtectedTokenPrefix, StringComparison.Ordinal))
            {
                channel.AccessToken = accessToken;
                channel.UpdatedAt = now;
                channel.UpdatedBy = userId;
            }

            return;
        }

        dbContext.Channels.Add(new Channel
        {
            Id = channelId,
            TenantId = tenantId,
            Type = ChannelTypes.Instagram,
            ExternalAccountId = externalAccountId,
            AccessToken = accessToken,
            RefreshToken = null,
            TokenExpiresAt = null,
            Status = ChannelStatuses.Connected,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = userId,
            UpdatedBy = userId
        });
    }
}
