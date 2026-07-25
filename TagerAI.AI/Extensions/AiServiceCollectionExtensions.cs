using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Polly;
using Polly.CircuitBreaker;
using TagerAI.AI.Agents;
using TagerAI.AI.Caching;
using TagerAI.AI.Prompts;
using TagerAI.AI.Providers;
using TagerAI.Common.Config;

namespace TagerAI.AI.Extensions;

public static class AiServiceCollectionExtensions
{
    public static IServiceCollection AddTagerAiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<AiProviderOptions>()
            .Bind(configuration.GetSection(AiProviderOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<AiProviderOptions>, AiProviderOptionsValidator>();

        services.AddOptions<AiSessionCacheOptions>()
            .Bind(configuration.GetSection(AiSessionCacheOptions.SectionName))
            .Validate(
                options => options.TimeToLiveMinutes is >= 1 and <= 1_440,
                "AiSessionCache:TimeToLiveMinutes must be between 1 and 1440.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.KeyPrefix),
                "AiSessionCache:KeyPrefix is required.")
            .ValidateOnStart();

        services.AddSingleton<IPromptProvider, ResourcePromptProvider>();
        services.AddSingleton<IAiSessionCache, DistributedAiSessionCache>();
        services.TryAddSingleton<ITagerAiAgentToolProvider, EmptyAgentToolProvider>();

        services.AddSingleton<ResiliencePipeline>(_ =>
            new ResiliencePipelineBuilder()
                .AddCircuitBreaker(new CircuitBreakerStrategyOptions
                {
                    FailureRatio = 0.5,
                    MinimumThroughput = 10,
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    BreakDuration = TimeSpan.FromSeconds(20),
                    ShouldHandle = new PredicateBuilder().Handle<Exception>(exception =>
                        exception is not System.ClientModel.ClientResultException
                        {
                            Status: 400 or 401 or 403 or 404
                        })
                })
                .Build());

        services.AddSingleton<AzureOpenAiProviderFactory>();

        foreach (var agentKey in AiProviderAgentKeys.All)
        {
            services.AddKeyedSingleton<IChatClient>(agentKey, (serviceProvider, _) =>
                serviceProvider.GetRequiredService<AzureOpenAiProviderFactory>().CreateClient(agentKey));
        }


        // ── Future registrations added here per story ────────────────────────
        // AI-SYS-01: keyed IChatClient per agent, OrchestratorAgent, GuardrailService
        services.AddScoped<TagerAI.AI.Agents.IOrchestratorAgent, TagerAI.AI.Agents.OrchestratorAgent>();
        services.AddKeyedSingleton<AIAgent>(AgentServiceKeys.Source(AgentNames.Orchestrator), (sp, _) =>
        {
            var proxy = new ScopedChatClientProxy<TagerAI.AI.Agents.IOrchestratorAgent>(sp, AgentNames.Orchestrator);
            return proxy.AsAIAgent(
                name: AgentNames.Orchestrator,
                description: $"TagerAI {AgentNames.Orchestrator} agent",
                loggerFactory: sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>(),
                services: sp
            ).AsBuilder()
             .UseOpenTelemetry(sourceName: AiTelemetry.AgentSourceName, configure: t => t.EnableSensitiveData = false)
             .Build(sp);
        });

        // AI-SYS-02: OrderAgent, SearchActiveProductsTool
        services.AddScoped<TagerAI.AI.Tools.SearchActiveProductsTool>();
        services.AddScoped<TagerAI.AI.Agents.IOrderAgent, TagerAI.AI.Agents.OrderAgent>();
        services.AddKeyedSingleton<AIAgent>(AgentServiceKeys.Source(AgentNames.Order), (sp, _) =>
        {
            var proxy = new ScopedChatClientProxy<TagerAI.AI.Agents.IOrderAgent>(sp, AgentNames.Order);
            return proxy.AsAIAgent(
                name: AgentNames.Order,
                description: $"TagerAI {AgentNames.Order} agent",
                loggerFactory: sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>(),
                services: sp
            ).AsBuilder()
             .UseOpenTelemetry(sourceName: AiTelemetry.AgentSourceName, configure: t => t.EnableSensitiveData = false)
             .Build(sp);
        });
        // AI-SYS-03: CustomerReplyAgent
        // AI-SYS-04: IEmbeddingService, PgVectorEmbeddingService
        // AI-SYS-07: MerchantTasksAgent, GetCustomerHistoryTool
        // AI-SYS-08: MemoryAgent, GetConversationMessagesTool
        // ─────────────────────────────────────────────────────────────────────

        return services;
    }

    private static class AiProviderAgentKeys
    {
        public static readonly string[] All =
        [
            AgentNames.Orchestrator,
            AgentNames.Order,
            AgentNames.CustomerReply,
            "merchant-tasks-agent",
            "memory-agent"
        ];
    }
}
