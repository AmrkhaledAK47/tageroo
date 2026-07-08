using Microsoft.AspNetCore.Identity;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.API.ServiceExtensions;

public static class IdentityServiceExtensions
{
    public static IServiceCollection AddApiIdentity(this IServiceCollection services)
    {
        services
            .AddIdentityCore<ApplicationUser>(options =>  // AddIdentityCore instead of AddIdentity
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;

                options.SignIn.RequireConfirmedEmail = true;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
                options.Lockout.AllowedForNewUsers = true;
            })
        .AddRoles<IdentityRole<Guid>>()          //  needed since AddIdentityCore doesn't add roles
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders()
        .AddSignInManager();                      

        return services;
    }
}
