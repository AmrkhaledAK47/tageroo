using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.BLL.Orchestrators;

namespace TagerAI.API.Controllers.AI;

/// <summary>
/// DEVELOPMENT ONLY - Temporary testing controller for AI pipeline validation.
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
    /// Validates the Intent Classification flow.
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

        var result = await _orchestrator.ClassifyMessageAsync(request.TenantId, request.ConversationId, request.Message, ct);
        
        return Ok(result);
    }

    /// <summary>
    /// Validates the Live Path Sticky-Routing Message Handling flow.
    /// POST /api/ai/test-handle-message
    /// </summary>
    [HttpPost("test-handle-message")]
    public async Task<IActionResult> TestHandleMessage([FromBody] TestHandleMessageRequest request, CancellationToken ct)
    {
        await _orchestrator.HandleIncomingMessageAsync(request.TenantId, request.ConversationId, request.MessageId, ct);
        return Ok(new { success = true });
    }

    /// <summary>
    /// DEVELOPMENT ONLY - Triggers a synchronous one-time backfill of embeddings for a tenant.
    /// TODO: Move to a proper background job (Hangfire) once the job infrastructure is finalized.
    /// </summary>
    [HttpPost("sync-embeddings/{tenantId:guid}")]
    public async Task<IActionResult> SyncEmbeddings(
        Guid tenantId,
        [FromServices] TagerAI.AI.Embeddings.IEmbeddingService embeddingService,
        CancellationToken ct)
    {
        await embeddingService.SyncAllForTenantAsync(tenantId, ct);
        return Ok(new { success = true, message = "Backfill completed. Check logs for details." });
    }

    /// <summary>
    /// DEVELOPMENT ONLY - Generates product embeddings.
    /// POST /api/dev/generate-product-embeddings
    /// </summary>
    [HttpPost("/api/dev/generate-product-embeddings")]
    public async Task<IActionResult> GenerateProductEmbeddings(
        [FromServices] TagerAI.AI.Embeddings.IEmbeddingService embeddingService,
        [FromServices] TagerAI.Common.Tenancy.ICurrentTenantAccessor currentTenantAccessor,
        CancellationToken ct)
    {
        var tenantId = currentTenantAccessor.TenantId ?? TagerAI.Common.Config.DevUiTestingConstants.TenantId;
        using (currentTenantAccessor.UseTenant(tenantId))
        {
            var stats = await embeddingService.GenerateProductEmbeddingsAsync(tenantId, ct);
            return Ok(stats);
        }
    }
}

public class TestIntentRequest
{
    public Guid TenantId { get; set; }
    public Guid ConversationId { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class TestHandleMessageRequest
{
    public Guid TenantId { get; set; }
    public Guid ConversationId { get; set; }
    public Guid MessageId { get; set; }
}
