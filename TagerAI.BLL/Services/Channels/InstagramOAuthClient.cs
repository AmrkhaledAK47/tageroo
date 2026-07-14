using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;

namespace TagerAI.BLL.Services.Channels;

public sealed class InstagramOAuthClient : IInstagramOAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly InstagramSettings _settings;

    public InstagramOAuthClient(HttpClient httpClient, IOptions<InstagramSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }

    public string BuildAuthorizationUrl(string state)
    {
        return QueryHelpers.AddQueryString(_settings.AuthorizationUrl, new Dictionary<string, string?>
        {
            ["client_id"] = _settings.AppId,
            ["redirect_uri"] = _settings.CallbackUrl,
            ["response_type"] = "code",
            ["scope"] = string.Join(',', _settings.Scopes),
            ["state"] = state
        });
    }

    public async Task<InstagramOAuthToken> ExchangeCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsync(_settings.TokenUrl, new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = _settings.AppId,
            ["client_secret"] = _settings.AppSecret,
            ["grant_type"] = "authorization_code",
            ["redirect_uri"] = _settings.CallbackUrl,
            ["code"] = code
        }), cancellationToken);
        response.EnsureSuccessStatusCode();

        var shortToken = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
        var accessToken = shortToken.GetProperty("access_token").GetString()
            ?? throw new InvalidOperationException("Instagram token response did not contain access_token.");

        var longLivedUrl = QueryHelpers.AddQueryString($"{_settings.GraphApiBaseUrl.TrimEnd('/')}/access_token", new Dictionary<string, string?>
        {
            ["grant_type"] = "ig_exchange_token",
            ["client_secret"] = _settings.AppSecret,
            ["access_token"] = accessToken
        });
        using var longLivedResponse = await _httpClient.GetAsync(longLivedUrl, cancellationToken);
        longLivedResponse.EnsureSuccessStatusCode();
        var longLived = await longLivedResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
        var longLivedToken = longLived.GetProperty("access_token").GetString()
            ?? throw new InvalidOperationException("Instagram long-lived token response did not contain access_token.");
        DateTimeOffset? expiresAt = longLived.TryGetProperty("expires_in", out var expiresIn) && expiresIn.TryGetInt64(out var seconds)
            ? DateTimeOffset.UtcNow.AddSeconds(seconds)
            : null;

        return new InstagramOAuthToken(longLivedToken, expiresAt);
    }
}
