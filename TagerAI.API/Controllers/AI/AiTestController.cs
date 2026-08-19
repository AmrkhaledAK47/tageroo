#if DEBUG
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.BLL.Orchestrators;
using TagerAI.Common.Constants;

namespace TagerAI.API.Controllers.AI;

/// <summary>
/// DEVELOPMENT / DEBUG ONLY — Temporary testing controller for AI pipeline validation.
///
/// ⚠️ TODO: DELETE THIS ENTIRE CONTROLLER before the first real pilot or production deployment.
///          Do NOT rely on #if DEBUG or [Authorize] as permanent production security controls.
///          This controller must be removed, not just gated.
/// </summary>
[ApiController]
[Route("api/ai/[action]")]
[Authorize(Roles = PlatformRoles.Admin)]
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
    /// DEVELOPMENT ONLY - Triggers a synchronous one-time backfill of embeddings for a tenant
    /// (always regenerates, even if an embedding already exists).
    /// POST /api/ai/sync-embeddings/{tenantId}
    /// </summary>
    [HttpPost("sync-embeddings/{tenantId:guid}")]
    [ActionName("sync-embeddings")]
    [AllowAnonymous] // Allow anonymous access for testing purposes; remove in production.

    public async Task<IActionResult> SyncEmbeddings(
        Guid tenantId,
        [FromServices] TagerAI.AI.Embeddings.IEmbeddingService embeddingService,
        CancellationToken ct)
    {
        await embeddingService.SyncAllForTenantAsync(tenantId, ct);
        return Ok(new { success = true, message = "Backfill completed. Check logs for details." });
    }

    /// <summary>
    /// DEVELOPMENT ONLY - Generates product embeddings for a tenant, skipping variants that
    /// already have an embedding (idempotent).
    /// POST /api/ai/generate-product-embeddings/{tenantId}
    /// </summary>
    [HttpPost("generate-product-embeddings/{tenantId:guid}")]
    [ActionName("generate-product-embeddings")]
    [AllowAnonymous] // Allow anonymous access for testing purposes; remove in production.
    public async Task<IActionResult> GenerateProductEmbeddings(
        Guid tenantId,
        [FromServices] TagerAI.AI.Embeddings.IEmbeddingService embeddingService,
        [FromServices] TagerAI.Common.Tenancy.ICurrentTenantAccessor currentTenantAccessor,
        CancellationToken ct)
    {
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
#endif
