using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.IntegrationTests;

internal sealed class TestChannelProvider : IChannelProvider
{
    private readonly List<string> _sentFrom = [];
    private readonly List<OutgoingMessageDto> _sentMessages = [];

    public string ChannelType => "instagram";
    public IReadOnlyList<string> SentFrom => _sentFrom;
    public IReadOnlyList<OutgoingMessageDto> SentMessages => _sentMessages;
    public string? FailNextKind { get; set; }

    public bool ValidateSignature(byte[] payload, string signatureHeader) => true;

    public List<ChannelWebhookEventDto> ParseWebhookEvents(string rawPayload) => [];

    public Task<SendMessageResultDto> SendMessageAsync(
        string senderExternalAccountId,
        OutgoingMessageDto message,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        _sentFrom.Add(senderExternalAccountId);
        _sentMessages.Add(message);
        if (FailNextKind == message.Kind)
        {
            FailNextKind = null;
            return Task.FromResult(new SendMessageResultDto
            {
                Success = false,
                ErrorMessage = "Simulated provider rejection."
            });
        }

        return Task.FromResult(new SendMessageResultDto
        {
            Success = true,
            ExternalMessageId = $"provider-{Guid.NewGuid():N}"
        });
    }

    public Task MarkSeenAsync(
        string senderExternalAccountId,
        string recipientExternalId,
        string accessToken,
        CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task<(string NewAccessToken, DateTimeOffset ExpiresAt)> RefreshAccessTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default) =>
        Task.FromResult((refreshToken, DateTimeOffset.UtcNow.AddDays(60)));
}

internal sealed class TestChannelProviderFactory(TestChannelProvider provider) : IChannelProviderFactory
{
    public IChannelProvider GetProvider(string channelType) => provider;
}

internal sealed class TestChannelTokenProtector : IChannelTokenProtector
{
    public string Protect(string plaintext) => plaintext;
    public string Unprotect(string protectedValue) => protectedValue;
    public bool IsProtected(string value) => true;
}
