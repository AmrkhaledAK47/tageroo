using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TagerAI.API.Validators;
using TagerAI.BLL.Services.Channels.Exceptions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/webhooks/instagram")]
public class InstagramWebhookController : ControllerBase
{
    private const string ChannelType = "instagram";
    private const string HubModeQueryKey = "hub.mode";
    private const string HubVerifyTokenQueryKey = "hub.verify_token";
    private const string HubChallengeQueryKey = "hub.challenge";

    private readonly IHmacValidator _hmacValidator;
    private readonly IChannelProviderFactory _factory;
    private readonly IWebhookOrchestrator _orchestrator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly InstagramSettings _settings;
    private readonly ILogger<InstagramWebhookController> _logger;

    public InstagramWebhookController(
        IHmacValidator hmacValidator,
        IChannelProviderFactory factory,
        IWebhookOrchestrator orchestrator,
        IUnitOfWork unitOfWork,
        IOptions<InstagramSettings> options,
        ILogger<InstagramWebhookController> logger)
    {
        _hmacValidator = hmacValidator;
        _factory = factory;
        _orchestrator = orchestrator;
        _unitOfWork = unitOfWork;
        _settings = options.Value;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Verify()
    {
        var mode = Request.Query[HubModeQueryKey].ToString();
        var verifyToken = Request.Query[HubVerifyTokenQueryKey].ToString();
        var challenge = Request.Query[HubChallengeQueryKey].ToString();

        if (mode != "subscribe" || verifyToken != _settings.WebhookVerifyToken)
        {
            _logger.LogWarning(
                "Instagram webhook verification failed. Mode: {Mode}. VerifyToken: {VerifyToken}",
                mode,
                false);

            return Forbid();
        }

        _logger.LogInformation("Instagram webhook verification successful");

        return Content(challenge, "text/plain");
    }

    [HttpPost]
    public async Task<IActionResult> Receive()
    {
        var (isValid, rawBody) = await _hmacValidator.ValidateAsync(Request, ChannelType);

        if (!isValid)
        {
            _logger.LogWarning("Invalid Instagram webhook signature - request rejected");
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        try
        {
            var provider = _factory.GetProvider(ChannelType);
            var messages = provider.ParseWebhookPayload(rawBody);

            if (messages.Count == 0)
            {
                _logger.LogInformation("Instagram webhook received with no actionable messages");
                return Ok();
            }

            foreach (var message in messages)
            {
                var channel = await _unitOfWork.Channels.GetByExternalAccountIdGloballyAsync(
                    ChannelType,
                    message.ExternalAccountId);

                if (channel is null)
                {
                    _logger.LogError(
                        "Channel not found for ExternalAccountId {ExternalAccountId} - webhook may be misconfigured",
                        message.ExternalAccountId);

                    continue;
                }

                try
                {
                    var result = await _orchestrator.HandleIncomingMessageAsync(
                        channel.TenantId,
                        message,
                        HttpContext.RequestAborted);

                    if (!result)
                    {
                        _logger.LogInformation(
                            "Duplicate message skipped: {ChannelMessageId}",
                            message.ChannelMessageId);
                    }
                }
                catch (ChannelNotFoundException)
                {
                    _logger.LogError(
                        "Channel not found for ExternalAccountId {ExternalAccountId} - webhook may be misconfigured",
                        message.ExternalAccountId);
                }
                catch (Exception exception)
                {
                    _logger.LogError(
                        exception,
                        "Unhandled error processing message {ChannelMessageId}",
                        message.ChannelMessageId);
                }
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled error receiving Instagram webhook");
        }

        return Ok();
    }
}
