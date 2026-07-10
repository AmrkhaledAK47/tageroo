using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.BLL.Infrastructure.Email;
using TagerAI.BLL.Services.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Services.Channels.Providers;
using TagerAI.BLL.Settings;
using TagerAI.BLL.Services;
using TagerAI.BLL.Services.Email;
using TagerAI.BLL.Services.Orders;
using TagerAI.BLL.Services.Tenants;
using TagerAI.BLL.Services.Catalog;
using TagerAI.BLL.Validators.Account;

namespace TagerAI.BLL.ServiceExtension;

public static class ServiceExtension
{
    public static IServiceCollection AddBLL(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<InstagramSettings>(configuration.GetSection(InstagramSettings.SectionName));

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddHttpClient<InstagramProvider>();
        services.AddScoped<IChannelProvider>(serviceProvider => serviceProvider.GetRequiredService<InstagramProvider>());
        services.AddScoped<IChannelProviderFactory, ChannelProviderFactory>();
        services.AddScoped<ICustomerResolver, CustomerResolver>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IWebhookOrchestrator, WebhookOrchestrator>();
        services.AddScoped<IOrderStatusService, OrderStatusService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ITenantService, TenantService>();

        services.AddScoped<IInvitationsService, InvitationsService>();
<<<<<<< HEAD


        services.AddScoped<IOutboundMessageService, OutboundMessageService>();
=======
        services.AddScoped<IOutboundMessageService, OutboundMessageService>();

>>>>>>> f9a1543c81898359da3f30e638ecd48a7d91ec09
        services.AddValidatorsFromAssemblyContaining<RegisterDTOValidator>();
        services.Configure<EmailSettings>(
        configuration.GetSection("Email"));


        return services;
    }
}
