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
[Route("api/messages")]
public sealed class MessagesController : ControllerBase
{
    private readonly IOutboundMessageService _outboundMessageService;

    public MessagesController(IOutboundMessageService outboundMessageService)
    {
        _outboundMessageService = outboundMessageService;
    }

    [HttpPost("{messageId:guid}/retry")]
    public async Task<IActionResult> Retry(Guid messageId, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var userId = User.GetUserId();
        if (!tenantId.HasValue || userId == Guid.Empty) return Unauthorized();

        try
        {
            var response = await _outboundMessageService.RetryAsync(tenantId.Value, messageId, userId, cancellationToken);
            return Ok(GeneralResult<SendMessageResponse>.Ok(response));
        }
        catch (NotFoundException exception)
        {
            return NotFound(GeneralResult<SendMessageResponse>.Fail(Errors.NotFound(exception.Message, "MessageNotFound")));
        }
    }
}
