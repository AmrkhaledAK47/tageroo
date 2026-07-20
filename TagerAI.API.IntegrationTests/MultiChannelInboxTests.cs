using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Repositories.Messaging;

namespace TagerAI.API.IntegrationTests;

public sealed class MultiChannelInboxTests(MultiChannelInboxFixture fixture)
    : IClassFixture<MultiChannelInboxFixture>
{
    [Fact]
    public async Task Database_migration_enables_pgvector()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Alias the selected column to "Value" so EF Core can map it to the string
        var extensionName = await context.Database
            .SqlQueryRaw<string>("SELECT extname AS \"Value\" FROM pg_extension WHERE extname = 'vector'")
            .SingleAsync();

        Assert.Equal("vector", extensionName);
    }


    [Fact]
    public async Task OpenApi_exposes_the_additive_M21_contract()
    {
        var response = await fixture.Client.GetAsync("/openapi/v1.json");
        response.EnsureSuccessStatusCode();
        var document = await response.Content.ReadAsStringAsync();

        Assert.Contains("productIds", document, StringComparison.Ordinal);
        Assert.Contains("productAttachments", document, StringComparison.Ordinal);
        Assert.Contains("deliveryParts", document, StringComparison.Ordinal);
        Assert.Contains("/api/public/stores/{tenantSlug}/products/{productId}", document, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Product_snapshot_remains_unchanged_after_catalog_edit()
    {
        var productId = Guid.NewGuid();
        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
        {
            var tenant = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
            using var tenantScope = tenant.UseTenant(
                MultiChannelInboxFixture.TenantId,
                MultiChannelInboxFixture.UserId,
                "owner");
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Products.Add(new Product
            {
                Id = productId,
                TenantId = MultiChannelInboxFixture.TenantId,
                Name = "Snapshot Product",
                BasePrice = 450m,
                Status = ProductStatuses.Active
            });
            context.ProductVariants.Add(new ProductVariant
            {
                Id = Guid.NewGuid(),
                TenantId = MultiChannelInboxFixture.TenantId,
                ProductId = productId,
                Price = 450m,
                Status = ProductStatuses.Active,
                Images =
                [
                    new VariantImage
                    {
                        Url = "https://cdn.example.test/snapshot-original.jpg",
                        IsPrimary = true
                    }
                ]
            });
            await context.SaveChangesAsync();
        }

        var send = await fixture.Client.PostAsJsonAsync(
            $"/api/conversations/{MultiChannelInboxFixture.ConversationAId}/messages",
            new SendMessageRequest
            {
                ClientMessageId = Guid.NewGuid(),
                ProductIds = [productId]
            });
        send.EnsureSuccessStatusCode();
        var sent = await send.Content.ReadFromJsonAsync<ApiEnvelope<SendMessageResponse>>();
        var messageId = sent!.Data!.MessageId;

        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
        {
            var tenant = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
            using var tenantScope = tenant.UseTenant(
                MultiChannelInboxFixture.TenantId,
                MultiChannelInboxFixture.UserId,
                "owner");
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var product = await context.Products.SingleAsync(item => item.Id == productId);
            product.Name = "Changed Product";
            product.BasePrice = 999m;
            await context.SaveChangesAsync();

            var snapshot = await context.MessageProductAttachments
                .AsNoTracking()
                .SingleAsync(item => item.MessageId == messageId);
            Assert.Equal("Snapshot Product", snapshot.ProductName);
            Assert.Equal(450m, snapshot.Price);
            Assert.Equal("https://cdn.example.test/snapshot-original.jpg", snapshot.ImageUrl);
        }
    }

    [Fact]
    public async Task Image_less_product_is_rejected_with_stable_error_code()
    {
        var productId = Guid.NewGuid();
        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
        {
            var tenant = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
            using var tenantScope = tenant.UseTenant(
                MultiChannelInboxFixture.TenantId,
                MultiChannelInboxFixture.UserId,
                "owner");
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Products.Add(new Product
            {
                Id = productId,
                TenantId = MultiChannelInboxFixture.TenantId,
                Name = "No Public Image",
                BasePrice = 100m,
                Status = ProductStatuses.Active
            });
            await context.SaveChangesAsync();
        }

        var response = await fixture.Client.PostAsJsonAsync(
            $"/api/conversations/{MultiChannelInboxFixture.ConversationAId}/messages",
            new SendMessageRequest
            {
                ClientMessageId = Guid.NewGuid(),
                ProductIds = [productId]
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<SendMessageResponse>>();
        Assert.Contains(
            result!.Errors,
            error => error.Code == "Catalog.ProductMessage.ImageRequired");
    }

    [Fact]
    public async Task Mixed_product_message_is_one_history_item_with_two_provider_dispatches()
    {
        var beforeCount = fixture.Factory.ChannelProvider.SentMessages.Count;
        var clientMessageId = Guid.NewGuid();
        var request = new SendMessageRequest
        {
            ClientMessageId = clientMessageId,
            Content = "These are available",
            ProductIds =
            [
                MultiChannelInboxFixture.ProductAId,
                MultiChannelInboxFixture.ProductBId
            ]
        };

        var response = await fixture.Client.PostAsJsonAsync(
            $"/api/conversations/{MultiChannelInboxFixture.ConversationAId}/messages",
            request);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<SendMessageResponse>>();

        Assert.NotNull(result?.Data?.Message);
        Assert.Equal("mixed", result.Data.Message.ContentType);
        Assert.Equal(2, result.Data.Message.ProductAttachments.Count);
        Assert.Equal(2, result.Data.Message.DeliveryParts.Count);
        Assert.All(result.Data.Message.DeliveryParts, part =>
        {
            Assert.Equal(1, part.AttemptCount);
            Assert.False(string.IsNullOrWhiteSpace(part.ProviderMessageId));
        });
        Assert.Equal(2, fixture.Factory.ChannelProvider.SentMessages.Count - beforeCount);
        Assert.Equal(
            new[] { MessageDispatchKinds.Text, MessageDispatchKinds.ProductCarousel },
            fixture.Factory.ChannelProvider.SentMessages.Skip(beforeCount).Select(item => item.Kind));
        Assert.Equal(2, fixture.Factory.ChannelProvider.SentMessages.Last().ProductCards.Count);

        var duplicate = await fixture.Client.PostAsJsonAsync(
            $"/api/conversations/{MultiChannelInboxFixture.ConversationAId}/messages",
            request);
        duplicate.EnsureSuccessStatusCode();
        Assert.Equal(beforeCount + 2, fixture.Factory.ChannelProvider.SentMessages.Count);
    }

    [Fact]
    public async Task Public_catalog_returns_only_the_shareable_product_contract()
    {
        var response = await fixture.Client.GetAsync(
            $"/api/public/stores/unified-store/products/{MultiChannelInboxFixture.ProductAId}");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<PublicProductDto>>();

        Assert.Equal("Blue Jacket", result?.Data?.Name);
        Assert.Equal("EGP", result?.Data?.CurrencyCode);
        Assert.StartsWith("https://", result?.Data?.ImageUrl);
    }

    [Fact]
    public async Task Retry_resends_only_the_failed_carousel_part()
    {
        var provider = fixture.Factory.ChannelProvider;
        var beforeCount = provider.SentMessages.Count;
        provider.FailNextKind = MessageDispatchKinds.ProductCarousel;
        var response = await fixture.Client.PostAsJsonAsync(
            $"/api/conversations/{MultiChannelInboxFixture.ConversationAId}/messages",
            new SendMessageRequest
            {
                ClientMessageId = Guid.NewGuid(),
                Content = "Text succeeds",
                ProductIds = [MultiChannelInboxFixture.ProductAId]
            });
        response.EnsureSuccessStatusCode();
        var failed = await response.Content.ReadFromJsonAsync<ApiEnvelope<SendMessageResponse>>();
        Assert.Equal(MessageDeliveryStatuses.Failed, failed?.Data?.DeliveryStatus);

        var retry = await fixture.Client.PostAsync(
            $"/api/messages/{failed!.Data!.MessageId}/retry",
            null);
        retry.EnsureSuccessStatusCode();
        var retried = await retry.Content.ReadFromJsonAsync<ApiEnvelope<SendMessageResponse>>();

        Assert.Equal(MessageDeliveryStatuses.Sent, retried?.Data?.DeliveryStatus);
        Assert.Equal(3, provider.SentMessages.Count - beforeCount);
        Assert.Equal(MessageDispatchKinds.ProductCarousel, provider.SentMessages.Last().Kind);
    }

    [Fact]
    public async Task Inbox_returns_all_accounts_with_channel_identity()
    {
        var response = await fixture.Client.GetAsync("/api/conversations?pageSize=25");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<PageEnvelope<ConversationSummaryDto>>>();

        Assert.NotNull(result?.Data);
        Assert.Equal(2, result.Data.TotalCount);
        Assert.Equal(
            new[] { MultiChannelInboxFixture.ChannelAId, MultiChannelInboxFixture.ChannelBId },
            result.Data.Items.Select(item => item.ChannelId).Order());
        Assert.All(result.Data.Items, item => Assert.False(string.IsNullOrWhiteSpace(item.ChannelDisplayName)));
    }

    [Fact]
    public async Task Inbox_filters_one_channel_and_returns_both_unread_scopes()
    {
        var conversations = await fixture.Client.GetFromJsonAsync<ApiEnvelope<PageEnvelope<ConversationSummaryDto>>>(
            $"/api/conversations?channelId={MultiChannelInboxFixture.ChannelAId}");
        var unread = await fixture.Client.GetFromJsonAsync<ApiEnvelope<UnreadCountDto>>(
            $"/api/conversations/unread-count?channelId={MultiChannelInboxFixture.ChannelAId}");

        Assert.Single(conversations!.Data!.Items);
        Assert.Equal(MultiChannelInboxFixture.ChannelAId, conversations.Data.Items[0].ChannelId);
        Assert.Equal(7, unread!.Data!.TotalUnreadCount);
        Assert.Equal(2, unread.Data.ChannelUnreadCount);
        Assert.Equal(MultiChannelInboxFixture.ChannelAId, unread.Data.ChannelId);
    }

    [Fact]
    public async Task Inbox_rejects_a_channel_owned_by_another_tenant()
    {
        var response = await fixture.Client.GetAsync(
            $"/api/conversations?channelId={MultiChannelInboxFixture.ForeignChannelId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Repository_scopes_threads_and_provider_messages_to_the_exact_channel()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var tenantAccessor = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
        using var tenantScope = tenantAccessor.UseTenant(MultiChannelInboxFixture.TenantId, MultiChannelInboxFixture.UserId, "owner");
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var conversations = scope.ServiceProvider.GetRequiredService<IConversationRepository>();
        var messages = scope.ServiceProvider.GetRequiredService<IMessageRepository>();

        const string sharedDispatchProviderId = "same-dispatch-provider-id";
        context.MessageDispatches.AddRange(
            new MessageDispatch
            {
                Id = Guid.NewGuid(),
                TenantId = MultiChannelInboxFixture.TenantId,
                MessageId = Guid.Parse("aaaaaaaa-9999-9999-9999-999999999999"),
                Kind = MessageDispatchKinds.Text,
                ProviderMessageId = sharedDispatchProviderId,
                Status = MessageDeliveryStatuses.Sent
            },
            new MessageDispatch
            {
                Id = Guid.NewGuid(),
                TenantId = MultiChannelInboxFixture.TenantId,
                MessageId = Guid.Parse("bbbbbbbb-9999-9999-9999-999999999999"),
                Kind = MessageDispatchKinds.Text,
                ProviderMessageId = sharedDispatchProviderId,
                Status = MessageDeliveryStatuses.Sent
            });
        await context.SaveChangesAsync();

        var alphaConversation = await conversations.GetByInstagramThreadIdAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.ChannelAId,
            "shared-thread");
        var betaConversation = await conversations.GetByInstagramThreadIdAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.ChannelBId,
            "shared-thread");
        var alphaMessage = await messages.GetByChannelMessageIdAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.ChannelAId,
            "same-provider-id");
        var betaMessage = await messages.GetByChannelMessageIdAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.ChannelBId,
            "same-provider-id");
        var alphaDispatch = await messages.GetDispatchByProviderMessageIdAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.ChannelAId,
            sharedDispatchProviderId);
        var betaDispatch = await messages.GetDispatchByProviderMessageIdAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.ChannelBId,
            sharedDispatchProviderId);

        Assert.Equal(MultiChannelInboxFixture.ConversationAId, alphaConversation?.Id);
        Assert.Equal(MultiChannelInboxFixture.ConversationBId, betaConversation?.Id);
        Assert.Equal(MultiChannelInboxFixture.ConversationAId, alphaMessage?.ConversationId);
        Assert.Equal(MultiChannelInboxFixture.ConversationBId, betaMessage?.ConversationId);
        Assert.Equal(MultiChannelInboxFixture.ConversationAId, alphaDispatch?.Message.ConversationId);
        Assert.Equal(MultiChannelInboxFixture.ConversationBId, betaDispatch?.Message.ConversationId);
    }

    [Fact]
    public async Task Outbound_send_uses_the_conversations_exact_connected_channel()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var tenantAccessor = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
        using var tenantScope = tenantAccessor.UseTenant(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.UserId,
            "owner");
        var outbound = scope.ServiceProvider.GetRequiredService<IOutboundMessageService>();

        var response = await outbound.SendAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.ConversationAId,
            "Reply from alpha",
            MultiChannelInboxFixture.UserId,
            Guid.NewGuid());

        Assert.True(response.Success);
        Assert.Equal("ig-a", fixture.Factory.ChannelProvider.SentFrom.Last());
        var realtime = fixture.Factory.InboxHub.ReceivedMessages.Last();
        Assert.Equal(MultiChannelInboxFixture.ChannelAId, realtime.Conversation.ChannelId);
        Assert.Equal("store_alpha", realtime.Conversation.ChannelDisplayName);
        Assert.Equal(7, realtime.TotalUnreadCount);
        Assert.Equal(2, realtime.ChannelUnreadCount);
    }

    [Fact]
    public async Task Read_event_and_mark_seen_action_use_the_conversations_exact_channel()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var tenantAccessor = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
        using var tenantScope = tenantAccessor.UseTenant(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.UserId,
            "owner");
        var inbox = scope.ServiceProvider.GetRequiredService<IInboxService>();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var response = await inbox.MarkReadAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.ConversationAId);

        Assert.True(response.Success);
        Assert.Equal(MultiChannelInboxFixture.ChannelAId, response.Data!.ChannelId);
        var action = await context.ChannelActionDeliveries
            .SingleAsync(item => item.ConversationId == MultiChannelInboxFixture.ConversationAId);
        Assert.Equal(MultiChannelInboxFixture.ChannelAId, action.ChannelId);
        var realtime = fixture.Factory.InboxHub.ReadEvents.Last();
        Assert.Equal(MultiChannelInboxFixture.ChannelAId, realtime.ChannelId);
        Assert.Equal(response.Data.TotalUnreadCount, realtime.TotalUnreadCount);
        Assert.Equal(response.Data.ChannelUnreadCount, realtime.ChannelUnreadCount);

        var conversation = await context.Conversations.FindAsync(MultiChannelInboxFixture.ConversationAId);
        conversation!.UnreadCount = 2;
        context.ChannelActionDeliveries.Remove(action);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task Channel_api_returns_persisted_display_names_for_every_account()
    {
        var channels = await fixture.Client.GetFromJsonAsync<ApiEnvelope<List<ChannelDto>>>("/api/channels");

        Assert.Equal(2, channels!.Data!.Count);
        Assert.Contains(channels.Data, channel =>
            channel.Id == MultiChannelInboxFixture.ChannelAId && channel.DisplayName == "store_alpha");
        Assert.Contains(channels.Data, channel =>
            channel.Id == MultiChannelInboxFixture.ChannelBId && channel.DisplayName == "store_beta");
    }

    [Fact]
    public async Task Instagram_oauth_persists_the_provider_username()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var tenantAccessor = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
        using var tenantScope = tenantAccessor.UseTenant(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.UserId,
            "owner");
        var service = scope.ServiceProvider.GetRequiredService<IInstagramConnectionService>();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        fixture.Factory.InstagramGraphApi.Account = new("ig-oauth", "oauth_store");
        var start = await service.StartAsync(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.UserId);
        var authorizationUri = new Uri(start.Data!.AuthorizationUrl);
        var state = QueryHelpers.ParseQuery(authorizationUri.Query)["state"].ToString();

        var completion = await service.CompleteAsync("oauth-code", state);

        Assert.True(completion.Success);
        var channel = await context.Channels.IgnoreQueryFilters()
            .SingleAsync(item => item.ExternalAccountId == "ig-oauth");
        Assert.Equal("oauth_store", channel.DisplayName);
        context.Channels.Remove(channel);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task Database_rejects_the_same_active_provider_account_across_tenants()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var tenantAccessor = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
        using var tenantScope = tenantAccessor.UseTenant(
            MultiChannelInboxFixture.OtherTenantId,
            MultiChannelInboxFixture.UserId,
            "owner");
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Channels.Add(new Channel
        {
            Id = Guid.NewGuid(),
            TenantId = MultiChannelInboxFixture.OtherTenantId,
            Type = ChannelTypes.Instagram,
            ExternalAccountId = "ig-a",
            DisplayName = "conflicting_store",
            AccessToken = "v1.integration-test-token",
            Status = ChannelStatuses.Connected
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_rejects_duplicate_active_threads_within_one_channel()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var tenantAccessor = scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>();
        using var tenantScope = tenantAccessor.UseTenant(
            MultiChannelInboxFixture.TenantId,
            MultiChannelInboxFixture.UserId,
            "owner");
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var transaction = await context.Database.BeginTransactionAsync();
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            TenantId = MultiChannelInboxFixture.TenantId,
            Name = "Duplicate Thread Customer"
        };
        context.Customers.Add(customer);
        context.Conversations.Add(new Conversation
        {
            Id = Guid.NewGuid(),
            TenantId = MultiChannelInboxFixture.TenantId,
            CustomerId = customer.Id,
            ChannelId = MultiChannelInboxFixture.ChannelAId,
            ChannelType = ChannelTypes.Instagram,
            InstagramThreadId = "shared-thread",
            Status = ConversationStatuses.Open
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        await transaction.RollbackAsync();
    }

    private sealed class ApiEnvelope<T>
    {
        public bool Success { get; init; }
        public T? Data { get; init; }
        public List<ApiError> Errors { get; init; } = [];
    }

    private sealed class ApiError
    {
        public string Code { get; init; } = string.Empty;
    }

    private sealed class PageEnvelope<T>
    {
        public List<T> Items { get; init; } = [];
        public int TotalCount { get; init; }
    }
}
