using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Tenancy;
using TagerAI.DAL.Repositories.CRM;
using TagerAI.DAL.Repositories.CSVOrderRep;
using TagerAI.DAL.Repositories.Customers;
using TagerAI.DAL.Repositories.FeatureFlags;
using TagerAI.DAL.Repositories.GenericRepository;
using TagerAI.DAL.Repositories.InvitationRepository;
using TagerAI.DAL.Repositories.MembershipRepository;
using TagerAI.DAL.Repositories.Messaging;
using TagerAI.DAL.Repositories.Notifications;
using TagerAI.DAL.Repositories.Orders;
using TagerAI.DAL.Repositories.RefreshTokenRepository;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.DAL.ServiceExtension;

public static class ServiceExtension
{
    public static IServiceCollection AddDAL(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddScoped<ICurrentTenantAccessor, CurrentTenantAccessor>();
        services.AddScoped<TenantConnectionInterceptor>();

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
            options.UseNpgsql(connectionString, npgsqlOptions => npgsqlOptions.UseVector())
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(serviceProvider.GetRequiredService<TenantConnectionInterceptor>()));


        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IMembershipRepository, MembershipRepository>();
        services.AddScoped<IChannelRepository, ChannelRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IWebhookDeliveryRepository, WebhookDeliveryRepository>();
        services.AddScoped<IChannelActionDeliveryRepository, ChannelActionDeliveryRepository>();
        services.AddScoped<IChannelOAuthStateRepository, ChannelOAuthStateRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerChannelRepository, CustomerChannelRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderDraftRepository, OrderDraftRepository>();
        services.AddScoped<IOrderStatusHistoryRepository, OrderStatusHistoryRepository>();
        services.AddScoped<ICSVOrderRepo, CSVOrderRepo>();
        services.AddScoped<IFeatureFlagRepository, FeatureFlagRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();

        services.AddScoped<IInvitationsRepository, InvitationsRepository>();
        services.AddScoped<IConversationTagRepository, ConversationTagRepository>();
        services.AddScoped<IConversationSummaryRepository, ConversationSummaryRepository>();
        services.AddScoped<ICustomerInsightRepository, CustomerInsightRepository>();
        services.AddScoped<ICustomerTagRelationRepository, CustomerTagRelationRepository>();

        return services;
    }
}
