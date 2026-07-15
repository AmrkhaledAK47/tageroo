using TagerAI.BLL.DTOs.Channels;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IChannelProvider
{
    /// <summary>
    /// The channel type this provider handles (e.g. "instagram").
    /// Used by ChannelProviderFactory for resolution.
    /// </summary>
    string ChannelType { get; }

    /// <summary>
    /// Validates the authenticity of an inbound webhook request using the channel's
    /// signature mechanism (e.g. HMAC-SHA256 for Instagram). Returns false if invalid.
    /// </summary>
    bool ValidateSignature(byte[] payload, string signatureHeader);

    /// <summary>
    /// Parses a raw webhook payload into zero or more normalized IncomingMessageDto.
    /// A single webhook delivery can contain multiple message events, hence a list.
    /// </summary>
    List<ChannelWebhookEventDto> ParseWebhookEvents(string rawPayload);

    /// <summary>
    /// Sends an outbound message through this channel using the provided access token.
    /// Implements exponential backoff retry on rate-limit (429) responses internally
    /// up to 3 attempts (1s, 2s, 4s delays) before returning a failure result.
    /// </summary>
    Task<SendMessageResultDto> SendMessageAsync(
        string senderExternalAccountId,
        string recipientExternalId,
        string content,
        string accessToken,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks the recipient's messages as seen on the external channel.
    /// </summary>
    Task MarkSeenAsync(
        string senderExternalAccountId,
        string recipientExternalId,
        string accessToken,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Refreshes an expiring access token. Returns the new token and its expiry.
    /// Throws NotSupportedException for channels that do not support token refresh.
    /// </summary>
    Task<(string NewAccessToken, DateTimeOffset ExpiresAt)> RefreshAccessTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}
