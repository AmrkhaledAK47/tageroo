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
    private const string TestJwtSecret = "integration-test-secret-key-at-least-32-bytes-long";
    private const string TestTokenEncryptionKey = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=";

    internal TestChannelProvider ChannelProvider { get; } = new();
    internal TestInboxHubService InboxHub { get; } = new();
    internal TestInstagramGraphApiClient InstagramGraphApi { get; } = new();

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Program validates configuration while WebApplication.CreateBuilder runs.
        // ConfigureWebHost runs too late for that boundary in CI, so provide a
        // complete, fake test configuration before the entry point starts.
        var testEnvironment = new Dictionary<string, string?>
        {
            ["ConnectionStrings__DefaultConnection"] = connectionString,
            ["JwtSettings__SecretKey"] = TestJwtSecret,
            ["JwtSettings__Issuer"] = "integration-tests",
            ["JwtSettings__Audience"] = "integration-tests",
            ["AiProvider__StartupCheckEnabled"] = "false",
            ["Instagram__AppId"] = "test-app",
            ["Instagram__AppSecret"] = "test-secret",
            ["Instagram__LongLivedTokenUrl"] = "https://graph.example.test/access_token",
            ["Instagram__CallbackUrl"] = "https://api.example.test/callback",
            ["Instagram__FrontendCompletionUrl"] = "http://localhost/settings/channels",
            ["Instagram__SubscribedWebhookFields__0"] = "messages",
            ["Instagram__WebhookVerifyToken"] = "verify-token",
            ["Instagram__TokenEncryptionKey"] = TestTokenEncryptionKey
        };
        var previousEnvironment = testEnvironment.ToDictionary(
            item => item.Key,
            item => Environment.GetEnvironmentVariable(item.Key));

        try
        {
            foreach (var setting in testEnvironment)
            {
                Environment.SetEnvironmentVariable(setting.Key, setting.Value);
            }

            return base.CreateHost(builder);
        }
        finally
        {
            foreach (var setting in previousEnvironment)
            {
                Environment.SetEnvironmentVariable(setting.Key, setting.Value);
            }
        }
    }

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
                ["JwtSettings:SecretKey"] = TestJwtSecret,
                ["JwtSettings:Issuer"] = "integration-tests",
                ["JwtSettings:Audience"] = "integration-tests",
                ["AiProvider:StartupCheckEnabled"] = "false",
                ["Instagram:AppId"] = "test-app",
                ["Instagram:AppSecret"] = "test-secret",
                ["Instagram:GraphApiBaseUrl"] = "https://graph.example.test",
                ["Instagram:LongLivedTokenUrl"] = "https://graph.example.test/access_token",
                ["Instagram:CallbackUrl"] = "https://api.example.test/callback",
                ["Instagram:FrontendCompletionUrl"] = "http://localhost/settings/channels",
                ["Instagram:SubscribedWebhookFields:0"] = "messages",
                ["Instagram:WebhookVerifyToken"] = "verify-token",
                ["Instagram:TokenEncryptionKey"] = TestTokenEncryptionKey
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
