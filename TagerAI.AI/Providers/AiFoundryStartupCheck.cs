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
        catch (System.ClientModel.ClientResultException ex) when (ex.Status is 400 or 401 or 403 or 404)
        {
            _logger.LogCritical(
                ex,
                "Fatal configuration error for Azure AI Foundry. API startup is blocked. Status Code: {StatusCode}, Error: {ErrorMessage}",
                ex.Status,
                ex.Message);

            throw new AiFoundryStartupException(
                $"Azure AI configuration error (Status {ex.Status}). API startup was blocked.",
                ex);
        }
        catch (Exception ex)
        {
            // All other exceptions (5xx, 429, 408, timeouts, DNS/socket failures) are treated as transient.
            _logger.LogWarning(
                ex,
                "Azure AI Foundry endpoint is temporarily unreachable. API startup will proceed, but AI features will be unavailable until readiness recovers. Exception Type: {ExceptionType}, Error: {ErrorMessage}",
                ex.GetType().Name,
                ex.Message);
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
