using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TagerAI.Common.Config;

namespace TagerAI.AI.Providers;

/// <summary>
/// Continuously reports whether the configured Foundry deployment can answer a minimal request.
/// </summary>
public sealed class AiFoundryHealthCheck : IHealthCheck
{
    private readonly AiFoundryConnectivityProbe _probe;
    private readonly ILogger<AiFoundryHealthCheck> _logger;
    private readonly IOptions<AiProviderOptions> _options;

    public AiFoundryHealthCheck(
        AiFoundryConnectivityProbe probe,
        ILogger<AiFoundryHealthCheck> logger,
        IOptions<AiProviderOptions> options)
    {
        _probe = probe;
        _logger = logger;
        _options = options;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Value.StartupCheckEnabled)
        {
            return HealthCheckResult.Healthy("Foundry startup check is disabled for this host.");
        }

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
