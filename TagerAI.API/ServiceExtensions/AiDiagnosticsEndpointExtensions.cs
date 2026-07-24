using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Options;
using TagerAI.AI.Agents;
using TagerAI.Common.Config;

namespace TagerAI.API.ServiceExtensions;

public static class AiDiagnosticsEndpointExtensions
{
    public static WebApplication MapAiDiagnostics(this WebApplication app)
    {
        var options = app.Configuration
            .GetSection(DevToolsOptions.SectionName)
            .Get<DevToolsOptions>() ?? new DevToolsOptions();

        if (!app.Environment.IsDevelopment() ||
            !options.Enabled ||
            !options.EnableAiTraceSmoke)
        {
            return app;
        }

        app.MapPost(
                "/internal/dev/ai/smoke",
                async (
                    [FromKeyedServices(AgentServiceKeys.OrchestratorSource)]
                    AIAgent agent,
                    IOptions<AiProviderOptions> providerOptions,
                    ILoggerFactory loggerFactory,
                    CancellationToken cancellationToken) =>
                {
                    var logger = loggerFactory.CreateLogger("AiTraceSmoke");
                    var stopwatch = Stopwatch.StartNew();

                    try
                    {
                        _ = await agent
                            .RunAsync("Reply with OK only.", cancellationToken: cancellationToken)
                            .ConfigureAwait(false);

                        stopwatch.Stop();
                        logger.LogInformation(
                            "Local AI trace smoke completed in {LatencyMs}ms with trace {TraceId}.",
                            stopwatch.ElapsedMilliseconds,
                            Activity.Current?.TraceId);

                        return Results.Ok(new
                        {
                            provider = "Microsoft Foundry",
                            model = providerOptions.Value.DeploymentNames[AgentNames.Orchestrator],
                            latencyMs = stopwatch.ElapsedMilliseconds,
                            traceId = Activity.Current?.TraceId.ToString()
                        });
                    }
                    catch (Exception exception)
                    {
                        stopwatch.Stop();
                        logger.LogWarning(
                            exception,
                            "Local AI trace smoke failed after {LatencyMs}ms.",
                            stopwatch.ElapsedMilliseconds);

                        return Results.Json(
                            new
                            {
                                code = "AiTraceSmokeFailed",
                                latencyMs = stopwatch.ElapsedMilliseconds,
                                traceId = Activity.Current?.TraceId.ToString()
                            },
                            statusCode: StatusCodes.Status503ServiceUnavailable);
                    }
                })
            .RequireAuthorization()
            .WithName("RunLocalAiTraceSmoke")
            .ExcludeFromDescription();

        return app;
    }
}
