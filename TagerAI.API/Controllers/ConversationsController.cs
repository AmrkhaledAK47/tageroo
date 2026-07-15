using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Exceptions;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/conversations")]
public class ConversationsController : ControllerBase
{
    private readonly IOutboundMessageService _outboundMessageService;
    private readonly IInboxService _inboxService;
    private readonly ILogger<ConversationsController> _logger;

    public ConversationsController(
        IOutboundMessageService outboundMessageService,
        IInboxService inboxService,
        ILogger<ConversationsController> logger)
    {
        _outboundMessageService = outboundMessageService;
        _inboxService = inboxService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetConversations(
        [FromQuery] Guid? channelId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        var result = await _inboxService.GetConversationsAsync(
            tenantId.Value,
            channelId,
            pageNumber,
            pageSize,
            cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount([FromQuery] Guid? channelId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        var result = await _inboxService.GetUnreadCountAsync(tenantId.Value, channelId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("{conversationId:guid}")]
    public async Task<IActionResult> GetConversation(Guid conversationId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        var result = await _inboxService.GetConversationAsync(tenantId.Value, conversationId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("{conversationId:guid}/messages")]
    public async Task<IActionResult> GetMessages(Guid conversationId, [FromQuery] string? before, [FromQuery] int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        var result = await _inboxService.GetMessagesAsync(tenantId.Value, conversationId, before, pageSize, cancellationToken);
        if (result.Success) return Ok(result);
        return result.Errors.Any(error => error.Type == Errors.NotFoundType) ? NotFound(result) : BadRequest(result);
    }

    [HttpPut("{conversationId:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid conversationId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        var result = await _inboxService.MarkReadAsync(tenantId.Value, conversationId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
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
                request.ClientMessageId,
                cancellationToken);

            return Ok(GeneralResult<SendMessageResponse>.Ok(response));
        }
        catch (NotFoundException exception)
        {
            return NotFound(GeneralResult<SendMessageResponse>.Fail(Errors.NotFound(exception.Message, "ConversationNotFound")));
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
