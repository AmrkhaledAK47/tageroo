using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.BLL.Infrastructure.Email;
using TagerAI.BLL.Jobs;
using TagerAI.BLL.Jobs.AiInsightsJob;
using TagerAI.BLL.Jobs.AiMemoryJob;
using TagerAI.BLL.Jobs.AIMemorySweepJob;
using TagerAI.BLL.Jobs.AiMessageProcessingJob;

using TagerAI.BLL.Jobs.ProductEmbeddingJob;
using TagerAI.BLL.Jobs.OrderNotificationJob;
using TagerAI.BLL.Jobs.UndoWindowJob;
using TagerAI.BLL.Orchestrators;
using TagerAI.BLL.Services;
using TagerAI.BLL.Services.Catalog;
using TagerAI.BLL.Services.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Services.Channels.Providers;
using TagerAI.BLL.Services.Customers;
using TagerAI.BLL.Services.CustomerTags;
using TagerAI.BLL.Services.Dashboard;
using TagerAI.BLL.Services.Email;
using TagerAI.BLL.Services.FeatureFlags;
using TagerAI.BLL.Services.Media;
using TagerAI.BLL.Services.Notifications;
using TagerAI.BLL.Services.Orders;
using TagerAI.BLL.Services.Search;
using TagerAI.BLL.Services.Tenants;
using TagerAI.BLL.Settings;
using TagerAI.BLL.Validators.Account;
using TagerAI.DAL.Repositories.Customers;

namespace TagerAI.BLL.ServiceExtension;

public static class ServiceExtension
{
    public static IServiceCollection AddBLL(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<InstagramSettings>()
            .Bind(configuration.GetSection(InstagramSettings.SectionName))
            .Validate(settings =>
                !string.IsNullOrWhiteSpace(settings.AppId) &&
                !string.IsNullOrWhiteSpace(settings.AppSecret) &&
                !string.IsNullOrWhiteSpace(settings.GraphApiBaseUrl) &&
                Uri.TryCreate(settings.LongLivedTokenUrl, UriKind.Absolute, out _) &&
                !string.IsNullOrWhiteSpace(settings.CallbackUrl) &&
                !string.IsNullOrWhiteSpace(settings.FrontendCompletionUrl) &&
                settings.SubscribedWebhookFields.Length > 0 &&
                settings.SubscribedWebhookFields.All(field => !string.IsNullOrWhiteSpace(field)) &&
                !string.IsNullOrWhiteSpace(settings.WebhookVerifyToken) &&
                !string.IsNullOrWhiteSpace(settings.TokenEncryptionKey),
                "Instagram configuration is incomplete.")
            .ValidateOnStart();

        services.AddOptions<StorefrontSettings>()
            .Bind(configuration.GetSection(StorefrontSettings.SectionName))
            .Validate(settings =>
                    Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttps || uri.IsLoopback) &&
                    settings.CurrencyCode.Length == 3 &&
                    !string.IsNullOrWhiteSpace(settings.ProductButtonTitle) &&
                    settings.ProductButtonTitle.Length <= 20,
                "Storefront configuration is invalid.")
            .ValidateOnStart();

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddHttpClient<InstagramProvider>();
        services.AddHttpClient<IInstagramOAuthClient, InstagramOAuthClient>();
        services.AddHttpClient<IInstagramGraphApiClient, InstagramGraphApiClient>();
        services.AddScoped<IChannelProvider>(serviceProvider => serviceProvider.GetRequiredService<InstagramProvider>());
        services.AddScoped<IChannelProviderFactory, ChannelProviderFactory>();
        services.AddScoped<ICustomerResolver, CustomerResolver>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IWebhookOrchestrator, WebhookOrchestrator>();
        services.AddScoped<IWebhookDeliveryService, WebhookDeliveryService>();
        services.AddScoped<IChannelActionDeliveryService, ChannelActionDeliveryService>();
        services.AddScoped<IMessageStatusService, MessageStatusService>();
        services.AddScoped<IInboxService, InboxService>();
        services.AddScoped<IChannelTokenProtector, AesGcmChannelTokenProtector>();
        services.AddScoped<IInstagramConnectionService, InstagramConnectionService>();
        services.AddScoped<IChannelTokenRefreshService, ChannelTokenRefreshService>();
        services.AddScoped<IOrderStatusService, OrderStatusService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderDraftService, OrderDraftService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationRecipientResolver, NotificationRecipientResolver>();
        services.AddScoped<IInvitationsService, InvitationsService>();
        services.AddScoped<TagerAI.BLL.Services.Messaging.Tags.IConversationTaggingService, TagerAI.BLL.Services.Messaging.Tags.ConversationTaggingService>();

        services.AddScoped<IOutboundMessageService, OutboundMessageService>();
        services.AddScoped<IProductCatalogOrchestrator, ProductCatalogOrchestrator>();
        services.AddScoped<IProductMessageSnapshotFactory, ProductMessageSnapshotFactory>();
        services.AddScoped<IPublicCatalogService, PublicCatalogService>();
        services.AddScoped<IMediaStorageService, AzureBlobStorageService>();
        services.AddValidatorsFromAssemblyContaining<RegisterDTOValidator>();
        services.Configure<EmailSettings>(
        configuration.GetSection("Email"));
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICustomerTagService, CustomerTagService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAlertEmailService, AlertEmailService>();
        services.AddHostedService<MorningAlertJob>();
        services.AddScoped<IFeatureFlagAccessPolicy, AllowAllFeatureFlagAccessPolicy>();
        services.AddScoped<IFeatureFlagOrchestrator, FeatureFlagOrchestrator>();
        services.AddScoped<IConversationTagService, ConversationTagService>();
        services.AddScoped<IAiInsightsJob, AiInsightsJob>();
        services.AddScoped<IAiMemoryJob, AiMemoryJob>();
        services.AddScoped<IAiMemoryDailySweepJob, AiMemoryDailySweepJob>();
        services.AddScoped<IUndoWindowJob, UndoWindowJob>();
        services.AddScoped<IHangfireHealthMonitorJob, HangfireHealthMonitorJob>();
        services.AddScoped<IProductEmbeddingJob, ProductEmbeddingJob>();
        services.AddScoped<IOrderNotificationJob, OrderNotificationJob>();

        // AI orchestrators — implementations are stubs until each story lands.
        // AI-SYS-01/02/03: live path (classify → draft → guardrail → persist/send)
        services.AddScoped<IAiMessageOrchestrator, AiMessageOrchestrator>();
        services.AddScoped<IAiMessageProcessingJob, AiMessageProcessingJob>();
        // AI-SYS-07: background — persist MerchantTasksAgent output (tags + insights)
        services.AddScoped<IAiInsightsOrchestrator, AiInsightsOrchestrator>();
        // AI-SYS-08: background — persist MemoryAgent output (conversation summaries)
        services.AddScoped<IAiMemoryOrchestrator, AiMemoryOrchestrator>();

        return services;
    }
}
