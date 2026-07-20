using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Providers;
using TagerAI.BLL.Settings;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.BLL.Tests.Services.Channels;

public sealed class InstagramProviderProductTests
{
    [Fact]
    public async Task Sends_product_cards_as_one_generic_template()
    {
        var handler = new CaptureHandler();
        var provider = new InstagramProvider(
            new HttpClient(handler),
            Options.Create(new InstagramSettings { GraphApiBaseUrl = "https://graph.instagram.com/v25.0" }),
            NullLogger<InstagramProvider>.Instance);
        var message = new OutgoingMessageDto
        {
            RecipientExternalId = "recipient-1",
            Kind = MessageDispatchKinds.ProductCarousel,
            ProductCards =
            [
                new OutgoingProductCardDto
                {
                    Title = "Blue jacket",
                    Subtitle = "EGP 1200.00",
                    ImageUrl = "https://cdn.example.test/jacket.jpg",
                    ProductUrl = "https://shop.example.test/store/demo/products/00000000-0000-0000-0000-000000000001",
                    ButtonTitle = "View product"
                },
                new OutgoingProductCardDto
                {
                    Title = "Red dress",
                    Subtitle = "EGP 900.00",
                    ImageUrl = "https://cdn.example.test/dress.jpg",
                    ProductUrl = "https://shop.example.test/store/demo/products/00000000-0000-0000-0000-000000000002",
                    ButtonTitle = "View product"
                }
            ]
        };

        var result = await provider.SendMessageAsync("ig-account", message, "secret-token");

        Assert.True(result.Success);
        Assert.Equal("provider-message", result.ExternalMessageId);
        Assert.Equal("Bearer", handler.Request!.Headers.Authorization?.Scheme);
        Assert.Equal("secret-token", handler.Request.Headers.Authorization?.Parameter);
        using var json = JsonDocument.Parse(handler.Body!);
        var attachment = json.RootElement.GetProperty("message").GetProperty("attachment");
        Assert.Equal("template", attachment.GetProperty("type").GetString());
        var payload = attachment.GetProperty("payload");
        Assert.Equal("generic", payload.GetProperty("template_type").GetString());
        Assert.Equal(2, payload.GetProperty("elements").GetArrayLength());
    }

    private sealed class CaptureHandler : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"message_id\":\"provider-message\"}")
            };
        }
    }
}
