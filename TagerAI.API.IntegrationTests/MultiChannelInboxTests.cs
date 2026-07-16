using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Repositories.Messaging;

namespace TagerAI.API.IntegrationTests;

public sealed class MultiChannelInboxTests(MultiChannelInboxFixture fixture)
    : IClassFixture<MultiChannelInboxFixture>
{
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
        var conversations = scope.ServiceProvider.GetRequiredService<IConversationRepository>();
        var messages = scope.ServiceProvider.GetRequiredService<IMessageRepository>();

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

        Assert.Equal(MultiChannelInboxFixture.ConversationAId, alphaConversation?.Id);
        Assert.Equal(MultiChannelInboxFixture.ConversationBId, betaConversation?.Id);
        Assert.Equal(MultiChannelInboxFixture.ConversationAId, alphaMessage?.ConversationId);
        Assert.Equal(MultiChannelInboxFixture.ConversationBId, betaMessage?.ConversationId);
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
    }

    private sealed class PageEnvelope<T>
    {
        public List<T> Items { get; init; } = [];
        public int TotalCount { get; init; }
    }
}
