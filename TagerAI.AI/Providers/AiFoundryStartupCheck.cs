using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TagerAI.AI.Providers;

/// <summary>
/// Prevents the host from starting when the configured Foundry endpoint cannot be reached.
/// </summary>
public sealed class AiFoundryStartupCheck : IHostedService
{
    private readonly AiFoundryConnectivityProbe _probe;
    private readonly ILogger<AiFoundryStartupCheck> _logger;

    public AiFoundryStartupCheck(
        AiFoundryConnectivityProbe probe,
        ILogger<AiFoundryStartupCheck> logger)
    {
        _probe = probe;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _probe.CheckAsync(cancellationToken);
            _logger.LogInformation("Foundry endpoint connectivity check succeeded.");
        }
        catch (Exception exception)
        {
            _logger.LogCritical(
                exception,
                "Foundry endpoint unreachable. API startup is blocked until the Azure AI Foundry endpoint, credentials, and deployment are available.");

            throw new AiFoundryStartupException(
                "Foundry endpoint unreachable. API startup was blocked.",
                exception);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

/// <summary>
/// Indicates that the required Azure AI Foundry startup connectivity check failed.
/// </summary>
public sealed class AiFoundryStartupException : InvalidOperationException
{
    public AiFoundryStartupException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
