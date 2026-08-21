using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.OpenAI;
using Microsoft.Extensions.AI;
using TagerAI.AI.Agents;
using TagerAI.AI.Extensions;
using TagerAI.AI.Providers;
using TagerAI.API.DevTools;
using TagerAI.Common.Config;

namespace TagerAI.API.ServiceExtensions;

public static class AgentDevToolsExtensions
{
    public static WebApplicationBuilder AddTagerAiAgentRuntime(
        this WebApplicationBuilder builder)
    {
        var devToolsEnabled = IsEnabled(builder.Environment, builder.Configuration);

        if (devToolsEnabled)
        {
            builder.Services.AddSingleton<ITagerAiAgentToolProvider, ReplayAgentToolProvider>();
            
            // Register DevContext Bootstrapper
            builder.Services.AddScoped<TagerAI.AI.DevTools.IDevContextBootstrapper, TagerAI.AI.DevTools.DevContextBootstrapper>();

            // Register MockInboxAgent
            builder.Services.AddScoped<MockInboxAgent>();
            builder.Services.AddKeyedSingleton<AIAgent>(AgentServiceKeys.Source(AgentNames.MockInbox), (sp, _) =>
            {
                var proxy = new ScopedChatClientProxy<MockInboxAgent>(sp, AgentNames.MockInbox);
                return proxy.AsAIAgent(
                    options: new ChatClientAgentOptions { Name = AgentNames.MockInbox, Description = "Inbox Simulator" },
                    loggerFactory: sp.GetService<ILoggerFactory>(),
                    services: sp
                ).AsBuilder().Build(sp);
            });
        }

        builder.Services.AddTagerAiServices(builder.Configuration);

        if (!devToolsEnabled)
        {
            return builder;
        }

        foreach (var agentName in AgentNames.DevUiAgents)
        {
            builder.AddAIAgent(
                agentName,
                (serviceProvider, key) =>
                    serviceProvider.GetRequiredKeyedService<AIAgent>(
                        AgentServiceKeys.Source(key)));
        }

        builder.AddDevUI();
        builder.AddOpenAIResponses();
        builder.AddOpenAIConversations();

        return builder;
    }

    public static WebApplication MapTagerAiAgentDevTools(this WebApplication app)
    {
        if (!IsEnabled(app.Environment, app.Configuration))
        {
            return app;
        }

        app.MapOpenAIResponses();
        app.MapOpenAIConversations();
        app.MapDevUI();

        return app;
    }

    private static bool IsEnabled(
        IHostEnvironment environment,
        IConfiguration configuration) =>
        environment.IsDevelopment() &&
        configuration.GetValue<bool>($"{DevToolsOptions.SectionName}:Enabled");
}
