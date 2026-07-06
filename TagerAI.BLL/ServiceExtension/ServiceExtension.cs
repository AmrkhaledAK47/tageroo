using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.BLL.Infrastructure.Email;
using TagerAI.BLL.Services;
using TagerAI.BLL.Services.Email;
using TagerAI.BLL.Services.Tenants;
using TagerAI.BLL.Validators.Account;

namespace TagerAI.BLL.ServiceExtension;

public static class ServiceExtension
{
    public static IServiceCollection AddBLL(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddValidatorsFromAssemblyContaining<RegisterDTOValidator>();
        services.Configure<EmailSettings>(
           configuration.GetSection("Email"));


        return services;
    }
}
