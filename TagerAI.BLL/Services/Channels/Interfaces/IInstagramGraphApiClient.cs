namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IInstagramGraphApiClient
{
    Task<InstagramAccount> GetAccountAsync(
        string accessToken,
        CancellationToken cancellationToken = default);

    Task<InstagramUserProfile> GetUserProfileAsync(
        string instagramScopedUserId,
        string accessToken,
        CancellationToken cancellationToken = default);

    Task SubscribeToWebhooksAsync(
        string instagramUserId,
        string accessToken,
        CancellationToken cancellationToken = default);
}
