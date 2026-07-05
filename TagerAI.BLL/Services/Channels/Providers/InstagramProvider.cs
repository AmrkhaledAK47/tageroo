using System.Net;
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
        TimeSpan.FromSeconds(4)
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

    public bool ValidateSignature(string payload, string signatureHeader)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(payload) ||
                string.IsNullOrWhiteSpace(signatureHeader) ||
                string.IsNullOrWhiteSpace(_settings.AppSecret) ||
                !signatureHeader.StartsWith("sha256=", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var signatureHex = signatureHeader["sha256=".Length..];
            var providedSignature = Convert.FromHexString(signatureHex);
            var secretBytes = Encoding.UTF8.GetBytes(_settings.AppSecret);
            var payloadBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA256(secretBytes);
            var computedSignature = hmac.ComputeHash(payloadBytes);

            return providedSignature.Length == computedSignature.Length &&
                CryptographicOperations.FixedTimeEquals(providedSignature, computedSignature);
        }
        catch (Exception exception) when (exception is FormatException or ArgumentException or CryptographicException)
        {
            return false;
        }
    }

    public List<IncomingMessageDto> ParseWebhookPayload(string rawPayload)
    {
        var messages = new List<IncomingMessageDto>();

        if (string.IsNullOrWhiteSpace(rawPayload))
        {
            return messages;
        }

        try
        {
            using var document = JsonDocument.Parse(rawPayload);

            if (!document.RootElement.TryGetProperty("entry", out var entries) ||
                entries.ValueKind != JsonValueKind.Array)
            {
                return messages;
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

        return messages;
    }

    public async Task<SendMessageResultDto> SendMessageAsync(string recipientExternalId, string content, string accessToken)
    {
        for (var attempt = 0; attempt <= RetryDelays.Length; attempt++)
        {
            var response = await PostMessageAsync(recipientExternalId, content, accessToken);

            if (response.IsSuccessStatusCode)
            {
                var externalMessageId = await ReadStringPropertyAsync(response, "message_id");
                _logger.LogInformation("Instagram message sent successfully on attempt {Attempt}.", attempt + 1);

                return new SendMessageResultDto
                {
                    Success = true,
                    ExternalMessageId = externalMessageId
                };
            }

            var errorMessage = await response.Content.ReadAsStringAsync();

            if (response.StatusCode == HttpStatusCode.TooManyRequests && attempt < RetryDelays.Length)
            {
                var delay = RetryDelays[attempt];
                _logger.LogWarning(
                    "Instagram rate limit response on send attempt {Attempt}. Retrying after {DelaySeconds} seconds.",
                    attempt + 1,
                    delay.TotalSeconds);

                await Task.Delay(delay);
                continue;
            }

            var shouldRetry = response.StatusCode == HttpStatusCode.TooManyRequests;
            _logger.LogError(
                "Instagram send failed on attempt {Attempt}. StatusCode: {StatusCode}. Response: {Response}",
                attempt + 1,
                response.StatusCode,
                errorMessage);

            return new SendMessageResultDto
            {
                Success = false,
                ErrorMessage = errorMessage,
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

    public async Task<(string NewAccessToken, DateTimeOffset ExpiresAt)> RefreshAccessTokenAsync(string refreshToken)
    {
        var requestUri = $"{TrimmedBaseUrl}/refresh_access_token?grant_type=ig_refresh_token&access_token={Uri.EscapeDataString(refreshToken)}";
        var response = await _httpClient.GetAsync(requestUri);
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

    private string TrimmedBaseUrl => _settings.GraphApiBaseUrl.TrimEnd('/');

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
            messageIdElement.GetString() is not { Length: > 0 } channelMessageId)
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

    private async Task<HttpResponseMessage> PostMessageAsync(string recipientExternalId, string content, string accessToken)
    {
        var requestUri = $"{TrimmedBaseUrl}/me/messages?access_token={Uri.EscapeDataString(accessToken)}";
        var payload = new
        {
            recipient = new
            {
                id = recipientExternalId
            },
            message = new
            {
                text = content
            }
        };

        return await _httpClient.PostAsJsonAsync(requestUri, payload, JsonOptions);
    }

    private static async Task<string?> ReadStringPropertyAsync(HttpResponseMessage response, string propertyName)
    {
        var responseBody = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return null;
        }

        using var document = JsonDocument.Parse(responseBody);

        return document.RootElement.TryGetProperty(propertyName, out var property)
            ? property.GetString()
            : null;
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
