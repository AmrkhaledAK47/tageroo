using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TagerAI.API.Validators;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;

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
    private readonly IWebhookDeliveryService _deliveryService;
    private readonly InstagramSettings _settings;
    private readonly ILogger<InstagramWebhookController> _logger;

    public InstagramWebhookController(
        IHmacValidator hmacValidator,
        IWebhookDeliveryService deliveryService,
        IOptions<InstagramSettings> options,
        ILogger<InstagramWebhookController> logger)
    {
        _hmacValidator = hmacValidator;
        _deliveryService = deliveryService;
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
            var created = await _deliveryService.EnqueueAsync(ChannelType, rawBody, HttpContext.RequestAborted);
            return Ok(new { accepted = true, duplicate = !created });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unable to persist Instagram webhook delivery");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}
