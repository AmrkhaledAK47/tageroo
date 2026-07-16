using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using TagerAI.API.BackgroundServices;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Data.Context;

namespace TagerAI.API.IntegrationTests;

internal sealed class MultiChannelInboxFactory(string connectionString)
    : WebApplicationFactory<Program>
{
    internal TestChannelProvider ChannelProvider { get; } = new();
    internal TestInboxHubService InboxHub { get; } = new();
    internal TestInstagramGraphApiClient InstagramGraphApi { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = connectionString,
                ["Database:ApplyMigrationsOnStartup"] = "false",
                ["SeedData:Enabled"] = "false",
                ["Cors:AllowedOrigins:0"] = "http://localhost",
                ["JwtSettings:SecretKey"] = "integration-test-secret-key-at-least-32-bytes-long",
                ["JwtSettings:Issuer"] = "integration-tests",
                ["JwtSettings:Audience"] = "integration-tests",
                ["Instagram:AppId"] = "test-app",
                ["Instagram:AppSecret"] = "test-secret",
                ["Instagram:GraphApiBaseUrl"] = "https://graph.example.test",
                ["Instagram:LongLivedTokenUrl"] = "https://graph.example.test/access_token",
                ["Instagram:CallbackUrl"] = "https://api.example.test/callback",
                ["Instagram:FrontendCompletionUrl"] = "http://localhost/settings/channels",
                ["Instagram:SubscribedWebhookFields:0"] = "messages",
                ["Instagram:WebhookVerifyToken"] = "verify-token",
                ["Instagram:TokenEncryptionKey"] = Convert.ToBase64String(new byte[32])
            });
        });
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());
            services.RemoveAll<IChannelProviderFactory>();
            services.RemoveAll<IChannelTokenProtector>();
            services.RemoveAll<IInboxHubService>();
            services.RemoveAll<IInstagramOAuthClient>();
            services.RemoveAll<IInstagramGraphApiClient>();
            services.AddSingleton(ChannelProvider);
            services.AddSingleton<IChannelProviderFactory>(serviceProvider =>
                new TestChannelProviderFactory(serviceProvider.GetRequiredService<TestChannelProvider>()));
            services.AddSingleton<IChannelTokenProtector, TestChannelTokenProtector>();
            services.AddSingleton<IInboxHubService>(InboxHub);
            services.AddSingleton<IInstagramOAuthClient, TestInstagramOAuthClient>();
            services.AddSingleton<IInstagramGraphApiClient>(InstagramGraphApi);

            foreach (var descriptor in services
                         .Where(descriptor =>
                             descriptor.ServiceType == typeof(IHostedService) &&
                             (descriptor.ImplementationType == typeof(WebhookDeliveryWorker) ||
                              descriptor.ImplementationType == typeof(ChannelActionDeliveryWorker) ||
                              descriptor.ImplementationType == typeof(ChannelTokenRefreshWorker)))
                         .ToList())
            {
                services.Remove(descriptor);
            }

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthenticationHandler.AuthenticationScheme;
                    options.DefaultChallengeScheme = TestAuthenticationHandler.AuthenticationScheme;
                    options.DefaultScheme = TestAuthenticationHandler.AuthenticationScheme;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                    TestAuthenticationHandler.AuthenticationScheme,
                    _ => { });
        });
    }
}
