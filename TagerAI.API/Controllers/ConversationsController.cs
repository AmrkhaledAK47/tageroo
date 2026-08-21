using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.BLL.Exceptions;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Services.Orders;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;

namespace TagerAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/conversations")]
public class ConversationsController : ControllerBase
{
    private readonly IOutboundMessageService _outboundMessageService;
    private readonly IInboxService _inboxService;
    private readonly IOrderDraftService _orderDraftService;
    private readonly ILogger<ConversationsController> _logger;

    public ConversationsController(
        IOutboundMessageService outboundMessageService,
        IInboxService inboxService,
        IOrderDraftService orderDraftService,
        ILogger<ConversationsController> logger)
    {
        _outboundMessageService = outboundMessageService;
        _inboxService = inboxService;
        _orderDraftService = orderDraftService;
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
        if (!User.IsAgentOrAbove()) return Forbid();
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
        if (!User.IsAgentOrAbove()) return Forbid();
        var result = await _inboxService.GetUnreadCountAsync(tenantId.Value, channelId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("{conversationId:guid}")]
    public async Task<IActionResult> GetConversation(Guid conversationId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        if (!User.IsAgentOrAbove()) return Forbid();
        var result = await _inboxService.GetConversationAsync(tenantId.Value, conversationId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("{conversationId:guid}/messages")]
    public async Task<IActionResult> GetMessages(Guid conversationId, [FromQuery] string? before, [FromQuery] int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        if (!User.IsAgentOrAbove()) return Forbid();
        var result = await _inboxService.GetMessagesAsync(tenantId.Value, conversationId, before, pageSize, cancellationToken);
        if (result.Success) return Ok(result);
        return result.Errors.Any(error => error.Type == Errors.NotFoundType) ? NotFound(result) : BadRequest(result);
    }

    [HttpPut("{conversationId:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid conversationId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        if (!User.IsAgentOrAbove()) return Forbid();
        var result = await _inboxService.MarkReadAsync(tenantId.Value, conversationId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Sends a message from the authenticated agent to the customer
    /// in the specified conversation.
    /// </summary>
    [HttpPost("{conversationId:guid}/messages")]
    [ProducesResponseType(typeof(GeneralResult<SendMessageResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(GeneralResult<SendMessageResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(GeneralResult<SendMessageResponse>), StatusCodes.Status404NotFound)]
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

        if (!User.IsAgentOrAbove())
        {
            return Forbid();
        }

        try
        {
            var response = await _outboundMessageService.SendAsync(
                tenantId.Value,
                conversationId,
                request,
                agentId,
                cancellationToken: cancellationToken);

            return Ok(GeneralResult<SendMessageResponse>.Ok(response));
        }
        catch (NotFoundException exception)
        {
            return NotFound(GeneralResult<SendMessageResponse>.Fail(Errors.NotFound(exception.Message, "ConversationNotFound")));
        }
        catch (ProductMessageValidationException exception)
        {
            return BadRequest(GeneralResult<SendMessageResponse>.Fail(
                Errors.Validation(exception.Message, exception.Code)));
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unexpected error sending message to conversation {ConversationId}",
                conversationId);

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                GeneralResult<SendMessageResponse>.Fail(
                    Errors.Failure(
                        "The message could not be sent.",
                        ErrorCodes.Server.Unexpected)));
        }
    }

    [HttpGet("{conversationId:guid}/order-draft")]
    public async Task<IActionResult> GetOrderDraft(Guid conversationId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        if (!User.IsAgentOrAbove()) return Forbid();
        var result = await _orderDraftService.GetDraftAsync(tenantId.Value, conversationId, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{conversationId:guid}/order-draft")]
    public async Task<IActionResult> SaveOrderDraft(
        Guid conversationId,
        [FromBody] SaveOrderDraftRequest request,
        CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var userId = User.GetUserId();
        if (!tenantId.HasValue || userId == Guid.Empty) return Unauthorized();
        if (!User.IsAgentOrAbove()) return Forbid();
        var result = await _orderDraftService.SaveDraftAsync(tenantId.Value, conversationId, userId, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{conversationId:guid}/order-draft/confirm")]
    public async Task<IActionResult> ConfirmOrderDraft(Guid conversationId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var userId = User.GetUserId();
        if (!tenantId.HasValue || userId == Guid.Empty) return Unauthorized();
        if (!User.IsAgentOrAbove()) return Forbid();
        var result = await _orderDraftService.ConfirmDraftAsync(tenantId.Value, conversationId, userId, false,cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{conversationId:guid}/order-draft/items")]
    public async Task<IActionResult> ClearOrderDraftItems(Guid conversationId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var userId = User.GetUserId();
        if (!tenantId.HasValue || userId == Guid.Empty) return Unauthorized();
        if (!User.IsAgentOrAbove()) return Forbid();
        var result = await _orderDraftService.ClearDraftAsync(tenantId.Value, conversationId, userId, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("all/conversations")]
    public async Task<IActionResult> GetConversations(
    [FromQuery] Guid? channelId,
    [FromQuery] string? tags,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 20,
    CancellationToken cancellationToken = default)
    {
        var TenantId = User.GetTenantId();

        if (TenantId is null) return BadRequest(new { Message = "Tenant not found!" });
        if (!User.IsAgentOrAbove()) return Forbid();

        List<Guid>? tagIds = string.IsNullOrWhiteSpace(tags)
            ? null
            : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                  .Select(Guid.Parse)
                  .ToList();

        var result = await _inboxService.GetConversationsAsync(
            TenantId.Value, channelId, tagIds, pageNumber, pageSize, cancellationToken);

        if (!result.Success) return BadRequest(result.Errors);

        return Ok(result);
    }
}
