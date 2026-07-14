using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/channels")]
public sealed class ChannelsController : ControllerBase
{
    private readonly IInstagramConnectionService _connectionService;

    public ChannelsController(IInstagramConnectionService connectionService)
    {
        _connectionService = connectionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetChannels(CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        if (!tenantId.HasValue) return Unauthorized();
        return Ok(await _connectionService.GetChannelsAsync(tenantId.Value, cancellationToken));
    }

    [HttpPost("instagram/connect")]
    public async Task<IActionResult> ConnectInstagram(CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var userId = User.GetUserId();
        if (!tenantId.HasValue || userId == Guid.Empty) return Unauthorized();
        return Ok(await _connectionService.StartAsync(tenantId.Value, userId, cancellationToken));
    }

    [AllowAnonymous]
    [HttpGet("instagram/callback")]
    public async Task<IActionResult> InstagramCallback([FromQuery] string? code, [FromQuery] string? state, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(state))
        {
            return BadRequest("Instagram did not return the required authorization code and state.");
        }

        var result = await _connectionService.CompleteAsync(code, state, cancellationToken);
        return Redirect(result.RedirectUrl);
    }
}
