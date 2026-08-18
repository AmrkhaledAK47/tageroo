using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using TagerAI.BLL.Services.Channels.Exceptions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;

namespace TagerAI.BLL.Services.Channels;

public sealed class InstagramGraphApiClient : IInstagramGraphApiClient
{
    private readonly HttpClient _httpClient;
    private readonly InstagramSettings _settings;

    public InstagramGraphApiClient(HttpClient httpClient, IOptions<InstagramSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }

    public async Task<InstagramAccount> GetAccountAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        var url = QueryHelpers.AddQueryString($"{TrimmedBaseUrl}/me", "fields", "id,user_id,username");
        using var request = CreateAuthorizedRequest(HttpMethod.Get, url, accessToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InstagramGraphApiException("get_account", response.StatusCode, responseBody);
        }

        using var body = JsonDocument.Parse(responseBody);
        var root = body.RootElement;
        var id = root.TryGetProperty("user_id", out var userId)
            ? userId.ToString()
            : root.GetProperty("id").ToString();
        var username = root.TryGetProperty("username", out var usernameElement)
            ? usernameElement.GetString()
            : null;

        return new InstagramAccount(id, username);
    }

    public async Task<InstagramUserProfile> GetUserProfileAsync(
        string instagramScopedUserId,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        var endpoint = $"{TrimmedBaseUrl}/{Uri.EscapeDataString(instagramScopedUserId)}";
        var url = QueryHelpers.AddQueryString(endpoint, "fields", "name,username,profile_pic");
        using var request = CreateAuthorizedRequest(HttpMethod.Get, url, accessToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InstagramGraphApiException("get_user_profile", response.StatusCode, responseBody);
        }

        using var body = JsonDocument.Parse(responseBody);
        var root = body.RootElement;
        return new InstagramUserProfile(
            TryGetString(root, "name"),
            TryGetString(root, "username"),
            TryGetString(root, "profile_pic"));
    }

    public async Task SubscribeToWebhooksAsync(
        string instagramUserId,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        var endpoint = $"{TrimmedBaseUrl}/{Uri.EscapeDataString(instagramUserId)}/subscribed_apps";
        var url = QueryHelpers.AddQueryString(
            endpoint,
            "subscribed_fields",
            string.Join(',', _settings.SubscribedWebhookFields));
        using var request = CreateAuthorizedRequest(HttpMethod.Post, url, accessToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InstagramGraphApiException("subscribe_webhooks", response.StatusCode, responseBody);
        }

        using var body = JsonDocument.Parse(responseBody);
        if (!body.RootElement.TryGetProperty("success", out var success) || success.ValueKind != JsonValueKind.True)
        {
            throw new InstagramGraphApiException("subscribe_webhooks", response.StatusCode, responseBody);
        }
    }

    private string TrimmedBaseUrl => _settings.GraphApiBaseUrl.TrimEnd('/');

    private static HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string url, string accessToken)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return request;
    }

    private static string? TryGetString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var property) ? property.GetString() : null;
}
