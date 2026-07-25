using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.BLL.Orchestrators;

namespace TagerAI.API.Controllers.AI;

/// <summary>
/// DEVELOPMENT ONLY - Temporary testing controller for US-1 validation.
/// Must be removed after US-1 is verified.
/// </summary>
[ApiController]
[Route("api/ai/[action]")]
[AllowAnonymous]
public class AiTestController : ControllerBase
{
    private readonly IAiMessageOrchestrator _orchestrator;

    public AiTestController(IAiMessageOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    /// <summary>
    /// Validates the US-1 Intent Classification flow.
    /// Expects a simple JSON payload with the customer message.
    /// POST /api/ai/test-intent
    /// </summary>
    [HttpPost]
    [ActionName("test-intent")]
    public async Task<IActionResult> TestIntent([FromBody] TestIntentRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Customer message cannot be empty.");
        }

        var result = await _orchestrator.ClassifyMessageAsync(request.Message, ct);
        
        return Ok(result);
    }

    /// <summary>
    /// Validates the US-2 Order Extraction flow.
    /// Expects a JSON payload with an array of customer messages.
    /// POST /api/ai/test-order-extraction
    /// </summary>
    [HttpPost("test-order-extraction")]
    public async Task<IActionResult> TestOrderExtraction([FromBody] TestOrderExtractionRequest request, CancellationToken ct)
    {
        if (request.Messages == null || request.Messages.Count == 0)
        {
            return BadRequest("Customer messages cannot be empty.");
        }

        var result = await _orchestrator.HandleIncomingMessageAsync(request.Messages, ct);
        
        return Ok(result);
    }
}

public class TestIntentRequest
{
    public string Message { get; set; } = string.Empty;
}

public class TestOrderExtractionRequest
{
    public System.Collections.Generic.List<string> Messages { get; set; } = new();
}
