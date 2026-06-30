using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.BLL.Services;
using TagerAI.BLL.Services.Email;
using TagerAI.BLL.Validators.Account;

namespace TagerAI.BLL.ServiceExtension;

public static class ServiceExtension
{
    public static IServiceCollection AddBLL(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddValidatorsFromAssemblyContaining<RegisterDTOValidator>();
        return services;
    }
}
