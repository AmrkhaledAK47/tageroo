using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Exceptions;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/conversations")]
public class ConversationsController : ControllerBase
{
    private readonly IOutboundMessageService _outboundMessageService;
    private readonly ILogger<ConversationsController> _logger;

    public ConversationsController(
        IOutboundMessageService outboundMessageService,
        ILogger<ConversationsController> logger)
    {
        _outboundMessageService = outboundMessageService;
        _logger = logger;
    }

    /// <summary>
    /// Sends a message from the authenticated agent to the customer
    /// in the specified conversation.
    /// </summary>
    [HttpPost("{conversationId:guid}/messages")]
    public async Task<IActionResult> SendMessage(
        Guid conversationId,
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var agentId = User.GetUserId();

        if (tenantId is null || agentId == Guid.Empty)
        {
            return Unauthorized();
        }
        
        try
        {
            var response = await _outboundMessageService.SendAsync(
                tenantId.Value,
                conversationId,
                request.Content,
                agentId,
                cancellationToken);

            return Ok(response);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unexpected error sending message to conversation {ConversationId}",
                conversationId);

            return StatusCode(500, "An unexpected error occurred");
        }
    }
}
