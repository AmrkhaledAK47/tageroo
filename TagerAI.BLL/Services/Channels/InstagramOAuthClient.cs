using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;

namespace TagerAI.BLL.Services.Channels;

public sealed class InstagramOAuthClient : IInstagramOAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly InstagramSettings _settings;
    private readonly ILogger<InstagramOAuthClient> _logger;

    public InstagramOAuthClient(
        HttpClient httpClient,
        IOptions<InstagramSettings> options,
        ILogger<InstagramOAuthClient> logger)
    {
        _httpClient = httpClient;
        _settings = options.Value;
        _logger = logger;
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
        await EnsureOAuthSuccessAsync(response, "authorization_code_exchange", cancellationToken);

        var shortToken = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
        var accessToken = shortToken.GetProperty("access_token").GetString()
            ?? throw new InvalidOperationException("Instagram token response did not contain access_token.");

        var longLivedUrl = QueryHelpers.AddQueryString(_settings.LongLivedTokenUrl, new Dictionary<string, string?>
        {
            ["grant_type"] = "ig_exchange_token",
            ["client_secret"] = _settings.AppSecret,
            ["access_token"] = accessToken
        });
        using var longLivedResponse = await _httpClient.GetAsync(longLivedUrl, cancellationToken);
        await EnsureOAuthSuccessAsync(longLivedResponse, "long_lived_token_exchange", cancellationToken);
        var longLived = await longLivedResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
        var longLivedToken = longLived.GetProperty("access_token").GetString()
            ?? throw new InvalidOperationException("Instagram long-lived token response did not contain access_token.");
        DateTimeOffset? expiresAt = longLived.TryGetProperty("expires_in", out var expiresIn) && expiresIn.TryGetInt64(out var seconds)
            ? DateTimeOffset.UtcNow.AddSeconds(seconds)
            : null;

        return new InstagramOAuthToken(longLivedToken, expiresAt);
    }

    private async Task EnsureOAuthSuccessAsync(
        HttpResponseMessage response,
        string stage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var providerError = await ReadProviderErrorAsync(response, cancellationToken);
        _logger.LogWarning(
            "Instagram OAuth {Stage} failed. StatusCode: {StatusCode}, ProviderType: {ProviderType}, ProviderCode: {ProviderCode}, ProviderSubcode: {ProviderSubcode}, ProviderMessage: {ProviderMessage}, ProviderTraceId: {ProviderTraceId}",
            stage,
            (int)response.StatusCode,
            SafeLogValue(providerError.Type),
            providerError.Code?.ToString() ?? "not_provided",
            providerError.Subcode?.ToString() ?? "not_provided",
            SafeLogValue(providerError.Message),
            SafeLogValue(providerError.TraceId));

        throw new HttpRequestException(
            $"Instagram OAuth {stage} failed with HTTP {(int)response.StatusCode} and provider code {providerError.Code?.ToString() ?? "unknown"}.",
            inner: null,
            response.StatusCode);
    }

    private static async Task<ProviderError> ReadProviderErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (!document.RootElement.TryGetProperty("error", out var error))
            {
                return ProviderError.Empty;
            }

            return new ProviderError(
                ReadString(error, "type"),
                ReadInt32(error, "code"),
                ReadInt32(error, "error_subcode"),
                ReadString(error, "message"),
                ReadString(error, "fbtrace_id"));
        }
        catch (JsonException)
        {
            return ProviderError.Empty;
        }
    }

    private static string? ReadString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static int? ReadInt32(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) && value.TryGetInt32(out var result)
            ? result
            : null;

    private static string SafeLogValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "not_provided";
        }

        var sanitized = new string(value.Where(character => !char.IsControl(character)).ToArray()).Trim();
        return sanitized.Length <= 300 ? sanitized : sanitized[..300];
    }

    private sealed record ProviderError(
        string? Type,
        int? Code,
        int? Subcode,
        string? Message,
        string? TraceId)
    {
        public static ProviderError Empty { get; } = new(null, null, null, null, null);
    }
}
