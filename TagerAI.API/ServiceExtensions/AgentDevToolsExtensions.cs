using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.OpenAI;
using TagerAI.AI.Agents;
using TagerAI.AI.Extensions;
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
