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

        foreach (var agentName in AgentNames.DevUiAgents)
        {
            services.AddKeyedSingleton<AIAgent>(
                AgentServiceKeys.Source(agentName),
                (serviceProvider, _) =>
                {
                    var promptProvider = serviceProvider.GetRequiredService<IPromptProvider>();
                    var chatClient = serviceProvider.GetRequiredKeyedService<IChatClient>(agentName);
                    var tools = serviceProvider
                        .GetRequiredService<ITagerAiAgentToolProvider>()
                        .GetTools(agentName)
                        .ToList();

                    var agent = chatClient.AsAIAgent(
                        instructions: promptProvider.GetPrompt(agentName),
                        name: agentName,
                        description: $"TagerAI {agentName} agent",
                        tools: tools,
                        loggerFactory: serviceProvider.GetService<Microsoft.Extensions.Logging.ILoggerFactory>(),
                        services: serviceProvider);

                    return agent
                        .AsBuilder()
                        .UseOpenTelemetry(
                            sourceName: AiTelemetry.AgentSourceName,
                            configure: telemetry => telemetry.EnableSensitiveData = false)
                        .Build(serviceProvider);
                });
        }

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
