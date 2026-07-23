using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using TagerAI.Common.Config;

namespace TagerAI.API.Controllers.AI;

[ApiController]
[Route("api/ai/health")]
// Depending on requirements, you might want to secure this endpoint or leave it open for monitoring tools.
// If it needs auth, add [Authorize].
public class AiHealthController : ControllerBase
{
    private readonly ILogger<AiHealthController> _logger;
    private readonly IChatClient _chatClient;
    private readonly AiProviderOptions _options;

    public AiHealthController(
        ILogger<AiHealthController> logger,
        [FromKeyedServices("orchestrator")] IChatClient chatClient,
        IOptions<AiProviderOptions> options)
    {
        _logger = logger;
        _chatClient = chatClient;
        _options = options.Value;
    }

    /// <summary>
    /// Performs an on-demand, lightweight connectivity check against the Azure AI deployment.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CheckHealth(CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        
        try
        {
            // Enforce a strict 5-second timeout for the health check
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(5));

            // Minimal payload to avoid excessive token usage and latency
            await _chatClient.GetResponseAsync(
                [new ChatMessage(ChatRole.User, "Hi")],
                new ChatOptions { MaxOutputTokens = 10 },
                cts.Token);

            sw.Stop();
            
            var diagnostics = new
            {
                Provider = "Azure AI Foundry",
                Endpoint = _options.Endpoint,
                Status = "Healthy",
                LatencyMs = sw.ElapsedMilliseconds
            };

            _logger.LogInformation("Azure AI health check succeeded in {Latency}ms.", sw.ElapsedMilliseconds);
            return Ok(diagnostics);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogWarning(ex, "Azure AI health check failed after {Latency}ms.", sw.ElapsedMilliseconds);

            var errorDiagnostics = new
            {
                Provider = "Azure AI Foundry",
                Endpoint = _options.Endpoint,
                Status = "Unhealthy",
                LatencyMs = sw.ElapsedMilliseconds,
                Error = ex.Message,
                ExceptionType = ex.GetType().Name
            };

            // Return 503 Service Unavailable if Azure AI is unreachable
            return StatusCode(StatusCodes.Status503ServiceUnavailable, errorDiagnostics);
        }
    }
}
