namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IInstagramOAuthClient
{
    string BuildAuthorizationUrl(string state);
    Task<InstagramOAuthToken> ExchangeCodeAsync(string code, CancellationToken cancellationToken = default);
}
