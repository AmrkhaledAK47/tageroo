using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

namespace TagerAI.AI.Providers;

/// <summary>
/// Continuously reports whether the configured Foundry deployment can answer a minimal request.
/// </summary>
public sealed class AiFoundryHealthCheck : IHealthCheck
{
    private readonly AiFoundryConnectivityProbe _probe;
    private readonly ILogger<AiFoundryHealthCheck> _logger;

    public AiFoundryHealthCheck(
        AiFoundryConnectivityProbe probe,
        ILogger<AiFoundryHealthCheck> logger)
    {
        _probe = probe;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _probe.CheckAsync(cancellationToken);
            return HealthCheckResult.Healthy("Foundry endpoint is reachable.");
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Foundry endpoint health check failed.");
            return HealthCheckResult.Unhealthy("Foundry endpoint unreachable.", exception);
        }
    }
}
