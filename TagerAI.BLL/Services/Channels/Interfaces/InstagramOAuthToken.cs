namespace TagerAI.BLL.Services.Channels.Interfaces;

public sealed record InstagramOAuthToken(string AccessToken, DateTimeOffset? ExpiresAt);
