using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.API.Controllers;

[ApiController]
//[AllowAnonymous]
[ApiExplorerSettings(IgnoreApi = true)]
[Route("api/mock/webhook")]
public class MockWebhookController : ControllerBase
{
    private const string ChannelType = "instagram";

    private readonly IWebhookOrchestrator _orchestrator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<MockWebhookController> _logger;

    public MockWebhookController(
        IWebhookOrchestrator orchestrator,
        IUnitOfWork unitOfWork,
        IWebHostEnvironment environment,
        ILogger<MockWebhookController> logger)
    {
        _orchestrator = orchestrator;
        _unitOfWork = unitOfWork;
        _environment = environment;
        _logger = logger;
    }

    [HttpPost("instagram")]
    public async Task<IActionResult> SimulateInstagramIncomingMessage([FromBody] MockIncomingMessageRequest request)
    {
        if (!_environment.IsDevelopment())
        {
            return NotFound();
        }

        var channel = await _unitOfWork.Channels.GetByExternalAccountIdGloballyAsync(
            ChannelType,
            request.ExternalAccountId);

        if (channel is null)
        {
            _logger.LogInformation(
                "Mock Instagram webhook could not find channel for ExternalAccountId {ExternalAccountId}",
                request.ExternalAccountId);

            return NotFound($"No channel found for ExternalAccountId {request.ExternalAccountId}");
        }

        var dto = new IncomingMessageDto
        {
            ChannelType = ChannelType,
            ExternalAccountId = request.ExternalAccountId,
            SenderExternalId = request.SenderExternalId,
            SenderUsername = request.SenderUsername,
            ThreadId = request.ThreadId,
            ChannelMessageId = request.ChannelMessageId ?? $"mock_{Guid.NewGuid()}",
            Content = request.Content,
            ContentType = "text",
            Timestamp = DateTimeOffset.UtcNow
        };

        var result = await _orchestrator.HandleIncomingMessageAsync(
            channel.TenantId,
            dto,
            HttpContext.RequestAborted);

        return Ok(new { processed = result, messageId = dto.ChannelMessageId });
    }


    [HttpGet("env")]
    public IActionResult GetEnv([FromServices] IWebHostEnvironment env)
        => env.IsDevelopment() ? Ok(env.EnvironmentName) : NotFound();
}

public class MockIncomingMessageRequest
{
    public string ExternalAccountId { get; set; } = null!;

    public string SenderExternalId { get; set; } = null!;

    public string? ChannelMessageId { get; set; } = null!;

    public string? SenderUsername { get; set; }

    public string Content { get; set; } = null!;

    public string? ThreadId { get; set; }
}
