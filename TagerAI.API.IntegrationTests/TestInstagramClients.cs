using Microsoft.AspNetCore.WebUtilities;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.IntegrationTests;

internal sealed class TestInstagramOAuthClient : IInstagramOAuthClient
{
    public string BuildAuthorizationUrl(string state) =>
        QueryHelpers.AddQueryString("https://instagram.example.test/oauth", "state", state);

    public Task<InstagramOAuthToken> ExchangeCodeAsync(
        string code,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(new InstagramOAuthToken("oauth-access-token", DateTimeOffset.UtcNow.AddDays(60)));
}

internal sealed class TestInstagramGraphApiClient : IInstagramGraphApiClient
{
    public InstagramAccount Account { get; set; } = new("ig-oauth", "oauth_store");

    public Task<InstagramAccount> GetAccountAsync(
        string accessToken,
        CancellationToken cancellationToken = default) => Task.FromResult(Account);

    public Task<InstagramUserProfile> GetUserProfileAsync(string instagramScopedUserId, string accessToken, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task SubscribeToWebhooksAsync(
        string accountId,
        string accessToken,
        CancellationToken cancellationToken = default) => Task.CompletedTask;
}
