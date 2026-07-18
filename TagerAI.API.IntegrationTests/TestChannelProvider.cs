using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.IntegrationTests;

internal sealed class TestChannelProvider : IChannelProvider
{
    private readonly List<string> _sentFrom = [];

    public string ChannelType => "instagram";
    public IReadOnlyList<string> SentFrom => _sentFrom;

    public bool ValidateSignature(byte[] payload, string signatureHeader) => true;

    public List<ChannelWebhookEventDto> ParseWebhookEvents(string rawPayload) => [];

    public Task<SendMessageResultDto> SendMessageAsync(
        string senderExternalAccountId,
        string recipientExternalId,
        string content,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        _sentFrom.Add(senderExternalAccountId);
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
