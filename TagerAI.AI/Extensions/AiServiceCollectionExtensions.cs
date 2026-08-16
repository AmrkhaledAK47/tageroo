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
using TagerAI.AI.Guardrails;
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

        services.AddOptions<AiToolsOptions>()
            .Bind(configuration.GetSection(AiToolsOptions.SectionName));

        services.AddOptions<DevToolsOptions>()
            .Bind(configuration.GetSection(DevToolsOptions.SectionName));

        services.AddOptions<GuardrailOptions>()
            .Bind(configuration.GetSection(GuardrailOptions.SectionName));

        services.AddSingleton<IPromptProvider, ResourcePromptProvider>();
        services.AddSingleton<IAiSessionCache, DistributedAiSessionCache>();
        services.TryAddSingleton<ITagerAiAgentToolProvider, EmptyAgentToolProvider>();
        // AI-SYS-07 / US-7: MerchantTasksAgent, GetCustomerHistoryTool
        services.AddScoped<TagerAI.AI.Tools.GetCustomerHistoryTool>();
        services.AddScoped<TagerAI.AI.Tools.GetConversationMessagesTool>();
        services.AddScoped<TagerAI.AI.Agents.IMerchantTasksAgent, TagerAI.AI.Agents.MerchantTasksAgent>();

        // ── Deterministic Guardrail Layer ──────────────────────────────────────
        services.AddScoped<IGuardrailService, GuardrailService>();

        // ── Shared Redis session & context provider (Singleton — session-agnostic instance) ──
        // Single provider manages customer context framing + dialogue history in one Redis call.
        // Reads per-session identity from AsyncLocal SessionContext set by AiMessageOrchestrator before RunAsync.
        services.AddSingleton<TagerAiSessionContextProvider>();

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

        services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
            sp.GetRequiredService<AzureOpenAiProviderFactory>().CreateEmbeddingGenerator());

        // ── Live Agents Registrations ──────────────────────────────────────────
        // AI-SYS-01: OrchestratorAgent
        services.AddScoped<TagerAI.AI.Agents.IOrchestratorAgent, TagerAI.AI.Agents.OrchestratorAgent>();
        services.AddKeyedSingleton<AIAgent>(AgentServiceKeys.Source(AgentNames.Orchestrator), (sp, _) =>
        {
            var proxy = new ScopedChatClientProxy<TagerAI.AI.Agents.IOrchestratorAgent>(sp, AgentNames.Orchestrator);
            var sessionProvider = sp.GetRequiredService<TagerAiSessionContextProvider>();

            var options = new ChatClientAgentOptions
            {
                Name = AgentNames.Orchestrator,
                Description = $"TagerAI {AgentNames.Orchestrator} agent",
                AIContextProviders = [sessionProvider]
            };

            return proxy.AsAIAgent(
                options: options,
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
            var sessionProvider = sp.GetRequiredService<TagerAiSessionContextProvider>();

            var options = new ChatClientAgentOptions
            {
                Name = AgentNames.Order,
                Description = $"TagerAI {AgentNames.Order} agent",
                AIContextProviders = [sessionProvider]
            };

            return proxy.AsAIAgent(
                options: options,
                loggerFactory: sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>(),
                services: sp
            ).AsBuilder()
             .UseOpenTelemetry(sourceName: AiTelemetry.AgentSourceName, configure: t => t.EnableSensitiveData = false)
             .Build(sp);
        });

        // AI-SYS-03: CustomerReplyAgent
        services.AddScoped<TagerAI.AI.Agents.ICustomerReplyAgent, TagerAI.AI.Agents.CustomerReplyAgent>();
        services.AddKeyedSingleton<AIAgent>(AgentServiceKeys.Source(AgentNames.CustomerReply), (sp, _) =>
        {
            var proxy = new ScopedChatClientProxy<TagerAI.AI.Agents.ICustomerReplyAgent>(sp, AgentNames.CustomerReply);
            var sessionProvider = sp.GetRequiredService<TagerAiSessionContextProvider>();

            var options = new ChatClientAgentOptions
            {
                Name = AgentNames.CustomerReply,
                Description = $"TagerAI {AgentNames.CustomerReply} agent",
                AIContextProviders = [sessionProvider]
            };

            return proxy.AsAIAgent(
                options: options,
                loggerFactory: sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>(),
                services: sp
            ).AsBuilder()
             .UseOpenTelemetry(sourceName: AiTelemetry.AgentSourceName, configure: t => t.EnableSensitiveData = false)
             .Build(sp);
        });

        // AI-SYS-04: IEmbeddingService, PgVectorEmbeddingService
        services.AddScoped<TagerAI.AI.Embeddings.IEmbeddingService, TagerAI.AI.Embeddings.PgVectorEmbeddingService>();

        // AI-SYS-02 Persistence extra: Shared OrderDraft persistence helper
        services.AddScoped<TagerAI.AI.Services.IOrderDraftPersistenceService, TagerAI.AI.Services.OrderDraftPersistenceService>();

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
