using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.BLL.Managers.Account;
using TagerAI.BLL.Validators.Account;

namespace TagerAI.BLL.ServiceExtension;

public static class ServiceExtension
{
    public static IServiceCollection AddBLL(this IServiceCollection services)
    {
        services.AddScoped<IAccountManager, AccountManager>();
        services.AddValidatorsFromAssemblyContaining<RegisterDTOValidator>();
        return services;
    }
}
