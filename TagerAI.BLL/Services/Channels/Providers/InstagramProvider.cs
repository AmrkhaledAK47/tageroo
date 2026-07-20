using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Exceptions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.BLL.Services.Channels.Providers;

public class InstagramProvider : IChannelProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4),
        TimeSpan.FromSeconds(8),
        TimeSpan.FromSeconds(16),
        TimeSpan.FromSeconds(30)
    ];

    private readonly HttpClient _httpClient;
    private readonly InstagramSettings _settings;
    private readonly ILogger<InstagramProvider> _logger;

    public InstagramProvider(
        HttpClient httpClient,
        IOptions<InstagramSettings> options,
        ILogger<InstagramProvider> logger)
    {
        _httpClient = httpClient;
        _settings = options.Value;
        _logger = logger;
    }

    public string ChannelType => ChannelTypes.Instagram;

    public bool ValidateSignature(byte[] payload, string signatureHeader)
    {
        try
        {
            if (payload.Length == 0 ||
                string.IsNullOrWhiteSpace(signatureHeader) ||
                string.IsNullOrWhiteSpace(_settings.AppSecret) ||
                !signatureHeader.StartsWith("sha256=", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var signatureHex = signatureHeader["sha256=".Length..];
            var providedSignature = Convert.FromHexString(signatureHex);
            var secretBytes = Encoding.UTF8.GetBytes(_settings.AppSecret);
            using var hmac = new HMACSHA256(secretBytes);
            var computedSignature = hmac.ComputeHash(payload);

            return providedSignature.Length == computedSignature.Length &&
                CryptographicOperations.FixedTimeEquals(providedSignature, computedSignature);
        }
        catch (Exception exception) when (exception is FormatException or ArgumentException or CryptographicException)
        {
            return false;
        }
    }

    public List<ChannelWebhookEventDto> ParseWebhookEvents(string rawPayload)
    {
        var messages = new List<IncomingMessageDto>();

        if (string.IsNullOrWhiteSpace(rawPayload))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(rawPayload);

            if (!document.RootElement.TryGetProperty("entry", out var entries) ||
                entries.ValueKind != JsonValueKind.Array)
            {
                return [];
            }

            foreach (var entry in entries.EnumerateArray())
            {
                ParseEntry(entry, messages);
            }
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "Failed to parse Instagram webhook payload.");
        }

        var events = messages.Select(message => new ChannelWebhookEventDto
        {
            EventType = WebhookEventTypes.IncomingMessage,
            IncomingMessage = message
        }).ToList();

        ParseStatusEvents(rawPayload, events);
        return events;
    }

    public async Task<SendMessageResultDto> SendMessageAsync(
        string senderExternalAccountId,
        OutgoingMessageDto message,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentException.ThrowIfNullOrWhiteSpace(message.RecipientExternalId);

        for (var attempt = 0; attempt <= RetryDelays.Length; attempt++)
        {
            var endpoint = BuildMessagesEndpoint(senderExternalAccountId);
            using var response = await PostMessageAsync(endpoint, message, accessToken, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync();
            var graphError = TryReadGraphError(responseBody);

            if (response.IsSuccessStatusCode)
            {
                var externalMessageId = ReadStringProperty(responseBody, "message_id");
                _logger.LogInformation(
                    "Instagram message sent. Endpoint: {Endpoint}, RecipientId: {RecipientId}, GraphApiVersion: {GraphApiVersion}, StatusCode: {StatusCode}, MessageId: {MessageId}",
                    endpoint,
                    message.RecipientExternalId,
                    GraphApiVersion,
                    (int)response.StatusCode,
                    externalMessageId);

                return new SendMessageResultDto
                {
                    Success = true,
                    ExternalMessageId = externalMessageId
                };
            }

            if (response.StatusCode == HttpStatusCode.TooManyRequests && attempt < RetryDelays.Length)
            {
                var retryAfter = response.Headers.RetryAfter?.Delta;
                var delay = retryAfter.HasValue && retryAfter.Value > TimeSpan.Zero
                    ? TimeSpan.FromSeconds(Math.Min(retryAfter.Value.TotalSeconds, 30))
                    : RetryDelays[attempt];
                _logger.LogWarning(
                    "Instagram rate limit. Endpoint: {Endpoint}, RecipientId: {RecipientId}, GraphApiVersion: {GraphApiVersion}, StatusCode: {StatusCode}, GraphErrorCode: {GraphErrorCode}, GraphErrorSubcode: {GraphErrorSubcode}, FbTraceId: {FbTraceId}, Attempt: {Attempt}, RetryingAfterSeconds: {DelaySeconds}",
                    endpoint,
                    message.RecipientExternalId,
                    GraphApiVersion,
                    (int)response.StatusCode,
                    graphError?.Code,
                    graphError?.ErrorSubcode,
                    graphError?.FbTraceId,
                    attempt + 1,
                    delay.TotalSeconds);

                await Task.Delay(delay, cancellationToken);
                continue;
            }

            var shouldRetry = response.StatusCode == HttpStatusCode.TooManyRequests;
            _logger.LogError(
                "Instagram send failed. Endpoint: {Endpoint}, RecipientId: {RecipientId}, GraphApiVersion: {GraphApiVersion}, StatusCode: {StatusCode}, GraphErrorCode: {GraphErrorCode}, GraphErrorSubcode: {GraphErrorSubcode}, FbTraceId: {FbTraceId}, Attempt: {Attempt}",
                endpoint,
                message.RecipientExternalId,
                GraphApiVersion,
                (int)response.StatusCode,
                graphError?.Code,
                graphError?.ErrorSubcode,
                graphError?.FbTraceId,
                attempt + 1);

            return new SendMessageResultDto
            {
                Success = false,
                ErrorMessage = $"Instagram rejected the message with status {(int)response.StatusCode}.",
                ShouldRetry = shouldRetry
            };
        }

        return new SendMessageResultDto
        {
            Success = false,
            ErrorMessage = "Instagram send failed after retry attempts.",
            ShouldRetry = false
        };
    }

    public async Task<(string NewAccessToken, DateTimeOffset ExpiresAt)> RefreshAccessTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var requestUri = $"{TrimmedBaseUrl}/refresh_access_token?grant_type=ig_refresh_token&access_token={Uri.EscapeDataString(refreshToken)}";
        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InstagramTokenRefreshException(
                $"Instagram token refresh failed with status {(int)response.StatusCode}: {responseBody}");
        }

        try
        {
            using var document = JsonDocument.Parse(responseBody);
            var root = document.RootElement;

            if (!root.TryGetProperty("access_token", out var accessTokenElement) ||
                accessTokenElement.GetString() is not { Length: > 0 } accessToken)
            {
                throw new InstagramTokenRefreshException("Instagram token refresh response did not include access_token.");
            }

            if (!root.TryGetProperty("expires_in", out var expiresInElement) ||
                !expiresInElement.TryGetInt64(out var expiresInSeconds))
            {
                throw new InstagramTokenRefreshException("Instagram token refresh response did not include expires_in.");
            }

            var expiresAt = DateTimeOffset.UtcNow.AddSeconds(expiresInSeconds);

            // TODO: encrypt token before persisting via ITokenEncryptionService (not yet implemented).
            return (accessToken, expiresAt);
        }
        catch (JsonException exception)
        {
            throw new InstagramTokenRefreshException("Instagram token refresh response was malformed.", exception);
        }
    }

    public async Task MarkSeenAsync(
        string senderExternalAccountId,
        string recipientExternalId,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(senderExternalAccountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(recipientExternalId);
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        var endpoint = BuildMessagesEndpoint(senderExternalAccountId);
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(new
            {
                recipient = new { id = recipientExternalId },
                sender_action = ChannelActionTypes.MarkSeen
            }, options: JsonOptions)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new ChannelProviderException(
                "Instagram mark-seen request could not reach the provider.",
                null,
                isTransient: true,
                innerException: exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ChannelProviderException(
                "Instagram mark-seen request timed out.",
                null,
                isTransient: true,
                innerException: exception);
        }

        using (response)
        {
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation(
                    "Instagram conversation marked seen. SenderAccountId: {SenderAccountId}, RecipientId: {RecipientId}, StatusCode: {StatusCode}",
                    senderExternalAccountId,
                    recipientExternalId,
                    (int)response.StatusCode);
                return;
            }

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            var graphError = TryReadGraphError(responseBody);
            var isAuthenticationFailure = response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ||
                graphError?.Code == 190;
            var isTransient = response.StatusCode == HttpStatusCode.TooManyRequests ||
                (int)response.StatusCode >= 500;
            var retryAfter = GetRetryAfter(response);

            _logger.LogError(
                "Instagram mark-seen failed. SenderAccountId: {SenderAccountId}, RecipientId: {RecipientId}, StatusCode: {StatusCode}, GraphErrorCode: {GraphErrorCode}, GraphErrorSubcode: {GraphErrorSubcode}, FbTraceId: {FbTraceId}",
                senderExternalAccountId,
                recipientExternalId,
                (int)response.StatusCode,
                graphError?.Code,
                graphError?.ErrorSubcode,
                graphError?.FbTraceId);

            throw new ChannelProviderException(
                $"Instagram mark-seen failed with status {(int)response.StatusCode}.",
                response.StatusCode,
                isTransient,
                isAuthenticationFailure,
                retryAfter);
        }
    }

    private string TrimmedBaseUrl => _settings.GraphApiBaseUrl.TrimEnd('/');

    private string GraphApiVersion
    {
        get
        {
            var lastSegment = new Uri($"{TrimmedBaseUrl}/").Segments
                .LastOrDefault(segment => segment.StartsWith("v", StringComparison.OrdinalIgnoreCase));

            return lastSegment?.TrimEnd('/') ?? "unknown";
        }
    }

    private void ParseEntry(JsonElement entry, List<IncomingMessageDto> messages)
    {
        if (!entry.TryGetProperty("id", out var entryIdElement) ||
            entryIdElement.GetString() is not { Length: > 0 } externalAccountId ||
            !entry.TryGetProperty("messaging", out var messagingEvents) ||
            messagingEvents.ValueKind != JsonValueKind.Array)
        {
            return;
        }
        

        foreach (var messagingEvent in messagingEvents.EnumerateArray())
        {
            try
            {
                var message = ParseMessagingEvent(externalAccountId, messagingEvent);

                if (message is not null)
                {
                    messages.Add(message);
                }
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException)
            {
                _logger.LogWarning(exception, "Skipping malformed Instagram messaging event.");
            }
        }
    }

    private IncomingMessageDto? ParseMessagingEvent(string externalAccountId, JsonElement messagingEvent)
    {
        if (!messagingEvent.TryGetProperty("sender", out var sender) ||
            !sender.TryGetProperty("id", out var senderIdElement) ||
            senderIdElement.GetString() is not { Length: > 0 } senderExternalId ||
            !messagingEvent.TryGetProperty("message", out var messageElement) ||
            !messageElement.TryGetProperty("mid", out var messageIdElement) ||
            messageIdElement.GetString() is not { Length: > 0 } channelMessageId ||
            messageElement.TryGetProperty("is_echo", out var isEchoElement) &&
            isEchoElement.ValueKind == JsonValueKind.True)
        {
            return null;
        }

        var content = messageElement.TryGetProperty("text", out var textElement)
            ? textElement.GetString()
            : null;

        if (string.IsNullOrWhiteSpace(content))
        {
            return null;
        }

        return new IncomingMessageDto
        {
            ChannelType = ChannelType,
            ExternalAccountId = externalAccountId,
            SenderExternalId = senderExternalId,
            SenderUsername = TryReadSenderUsername(messagingEvent),
            ThreadId = TryReadThreadId(messagingEvent),
            ChannelMessageId = channelMessageId,
            Content = content,
            ContentType = "text",
            Timestamp = TryReadTimestamp(messagingEvent)
        };
    }

    private void ParseStatusEvents(string rawPayload, List<ChannelWebhookEventDto> events)
    {
        try
        {
            using var document = JsonDocument.Parse(rawPayload);
            if (!document.RootElement.TryGetProperty("entry", out var entries) || entries.ValueKind != JsonValueKind.Array) return;

            foreach (var entry in entries.EnumerateArray())
            {
                if (!entry.TryGetProperty("id", out var entryId) || entryId.GetString() is not { Length: > 0 } externalAccountId ||
                    !entry.TryGetProperty("messaging", out var messagingEvents) || messagingEvents.ValueKind != JsonValueKind.Array) continue;

                foreach (var messagingEvent in messagingEvents.EnumerateArray())
                {
                    var senderExternalId = messagingEvent.TryGetProperty("sender", out var sender) && sender.TryGetProperty("id", out var senderId)
                        ? senderId.GetString()
                        : null;

                    if (messagingEvent.TryGetProperty("delivery", out var delivery))
                    {
                        events.Add(CreateStatusEvent(externalAccountId, senderExternalId, delivery, MessageDeliveryStatuses.Delivered, messagingEvent));
                    }
                    else if (messagingEvent.TryGetProperty("read", out var read))
                    {
                        events.Add(CreateStatusEvent(externalAccountId, senderExternalId, read, MessageDeliveryStatuses.Read, messagingEvent));
                    }
                }
            }
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "Failed to parse Instagram delivery status events.");
        }
    }

    private static ChannelWebhookEventDto CreateStatusEvent(
        string externalAccountId,
        string? senderExternalId,
        JsonElement statusElement,
        string status,
        JsonElement messagingEvent)
    {
        var messageIds = new List<string>();
        if (statusElement.TryGetProperty("mids", out var mids) && mids.ValueKind == JsonValueKind.Array)
        {
            messageIds.AddRange(mids.EnumerateArray().Select(item => item.GetString()).OfType<string>());
        }

        var timestamp = TryReadTimestamp(messagingEvent);
        if (statusElement.TryGetProperty("watermark", out var watermark) && watermark.TryGetInt64(out var watermarkValue))
        {
            timestamp = watermarkValue > 10_000_000_000
                ? DateTimeOffset.FromUnixTimeMilliseconds(watermarkValue)
                : DateTimeOffset.FromUnixTimeSeconds(watermarkValue);
        }

        return new ChannelWebhookEventDto
        {
            EventType = WebhookEventTypes.MessageStatus,
            StatusUpdate = new MessageStatusUpdateDto
            {
                ExternalAccountId = externalAccountId,
                SenderExternalId = senderExternalId,
                ChannelMessageIds = messageIds,
                DeliveryStatus = status,
                Timestamp = timestamp
            }
        };
    }

    private string BuildMessagesEndpoint(string senderExternalAccountId)
    {
        return $"{TrimmedBaseUrl}/{Uri.EscapeDataString(senderExternalAccountId)}/messages";
    }

    private static TimeSpan? GetRetryAfter(HttpResponseMessage response)
    {
        if (response.Headers.RetryAfter?.Delta is { } delta && delta > TimeSpan.Zero)
        {
            return delta;
        }

        if (response.Headers.RetryAfter?.Date is { } date)
        {
            var delay = date - DateTimeOffset.UtcNow;
            return delay > TimeSpan.Zero ? delay : null;
        }

        return null;
    }

    private async Task<HttpResponseMessage> PostMessageAsync(
        string endpoint,
        OutgoingMessageDto message,
        string accessToken,
        CancellationToken cancellationToken)
    {
        object messagePayload = message.Kind switch
        {
            MessageDispatchKinds.Text when !string.IsNullOrWhiteSpace(message.Content) => new
            {
                text = message.Content
            },
            MessageDispatchKinds.ProductCarousel when message.ProductCards.Count > 0 => new
            {
                attachment = new
                {
                    type = "template",
                    payload = new
                    {
                        template_type = "generic",
                        elements = message.ProductCards.Select(card => new
                        {
                            title = card.Title,
                            image_url = card.ImageUrl,
                            subtitle = card.Subtitle,
                            default_action = new { type = "web_url", url = card.ProductUrl },
                            buttons = new[]
                            {
                                new { type = "web_url", url = card.ProductUrl, title = card.ButtonTitle }
                            }
                        })
                    }
                }
            },
            _ => throw new ArgumentException("The outbound Instagram message payload is invalid.", nameof(message))
        };

        var payload = new
        {
            recipient = new
            {
                id = message.RecipientExternalId
            },
            message = messagePayload
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(payload, options: JsonOptions)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return await _httpClient.SendAsync(request, cancellationToken);
    }

    private static string? ReadStringProperty(string responseBody, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return null;
        }

        using var document = JsonDocument.Parse(responseBody);

        return document.RootElement.TryGetProperty(propertyName, out var property)
            ? property.GetString()
            : null;
    }

    private static GraphApiError? TryReadGraphError(string responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(responseBody);

            if (!document.RootElement.TryGetProperty("error", out var error))
            {
                return null;
            }

            return new GraphApiError
            {
                Code = TryReadInt(error, "code"),
                ErrorSubcode = TryReadInt(error, "error_subcode"),
                FbTraceId = TryReadString(error, "fbtrace_id")
            };
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static int? TryReadInt(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) && property.TryGetInt32(out var value)
            ? value
            : null;
    }

    private static string? TryReadString(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property)
            ? property.GetString()
            : null;
    }

    private sealed class GraphApiError
    {
        public int? Code { get; init; }

        public int? ErrorSubcode { get; init; }

        public string? FbTraceId { get; init; }
    }

    private static DateTimeOffset TryReadTimestamp(JsonElement messagingEvent)
    {
        if (!messagingEvent.TryGetProperty("timestamp", out var timestampElement) ||
            !timestampElement.TryGetInt64(out var timestamp))
        {
            return DateTimeOffset.UtcNow;
        }

        var timestampLooksLikeMilliseconds = timestamp > 10_000_000_000;
        return timestampLooksLikeMilliseconds
            ? DateTimeOffset.FromUnixTimeMilliseconds(timestamp)
            : DateTimeOffset.FromUnixTimeSeconds(timestamp);
    }

    private static string? TryReadThreadId(JsonElement messagingEvent)
    {
        if (messagingEvent.TryGetProperty("thread", out var thread) &&
            thread.TryGetProperty("id", out var threadId))
        {
            return threadId.GetString();
        }

        return null;
    }

    private static string? TryReadSenderUsername(JsonElement messagingEvent)
    {
        if (messagingEvent.TryGetProperty("sender", out var sender) &&
            sender.TryGetProperty("username", out var username))
        {
            return username.GetString();
        }

        return null;
    }
}
