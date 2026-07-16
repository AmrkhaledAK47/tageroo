using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TagerAI.BLL.Settings;
using Xunit;

namespace TagerAI.BLL.Services.Channels;

public sealed class InstagramOAuthClientTests
{
    [Fact]
    public async Task ExchangeCode_uses_the_dedicated_unversioned_long_lived_token_url()
    {
        var handler = new QueueHandler(
            JsonResponse(HttpStatusCode.OK, new { access_token = "short-secret" }),
            JsonResponse(HttpStatusCode.OK, new { access_token = "long-secret", expires_in = 5_184_000 }));
        var client = CreateClient(handler, new CapturingLogger<InstagramOAuthClient>());

        var token = await client.ExchangeCodeAsync("authorization-code");

        Assert.Equal("long-secret", token.AccessToken);
        Assert.Equal(
            "https://graph.instagram.com/access_token",
            handler.RequestUris[1].GetLeftPart(UriPartial.Path));
        Assert.DoesNotContain("/v25.0/", handler.RequestUris[1].AbsoluteUri);
    }

    [Fact]
    public async Task ExchangeCode_logs_only_sanitized_provider_error_fields()
    {
        var logger = new CapturingLogger<InstagramOAuthClient>();
        var handler = new QueueHandler(
            JsonResponse(HttpStatusCode.OK, new { access_token = "short-secret" }),
            JsonResponse(HttpStatusCode.BadRequest, new
            {
                error = new
                {
                    message = "Invalid token type\r\n",
                    type = "OAuthException",
                    code = 190,
                    error_subcode = 460,
                    fbtrace_id = "trace-1"
                }
            }));
        var client = CreateClient(handler, logger);

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.ExchangeCodeAsync("authorization-code"));
        var logged = string.Join(Environment.NewLine, logger.Messages);

        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Contains("long_lived_token_exchange", logged);
        Assert.Contains("OAuthException", logged);
        Assert.Contains("190", logged);
        Assert.Contains("460", logged);
        Assert.Contains("Invalid token type", logged);
        Assert.Contains("trace-1", logged);
        Assert.DoesNotContain("short-secret", logged);
        Assert.DoesNotContain("authorization-code", logged);
        Assert.DoesNotContain("app-secret", logged);
    }

    private static InstagramOAuthClient CreateClient(
        HttpMessageHandler handler,
        ILogger<InstagramOAuthClient> logger) =>
        new(
            new HttpClient(handler),
            Options.Create(new InstagramSettings
            {
                AppId = "app-id",
                AppSecret = "app-secret",
                GraphApiBaseUrl = "https://graph.instagram.com/v25.0",
                TokenUrl = "https://api.instagram.com/oauth/access_token",
                LongLivedTokenUrl = "https://graph.instagram.com/access_token",
                CallbackUrl = "https://api.example.test/api/channels/instagram/callback"
            }),
            logger);

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, object body) => new(status)
    {
        Content = JsonContent.Create(body)
    };

    private sealed class QueueHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> _responses = new(responses);
        public List<Uri> RequestUris { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUris.Add(request.RequestUri!);
            return Task.FromResult(_responses.Dequeue());
        }
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) => Messages.Add(formatter(state, exception));
    }
}
