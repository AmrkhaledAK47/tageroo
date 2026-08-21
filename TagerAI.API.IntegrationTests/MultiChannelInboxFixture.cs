using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.Models.Catalog.Enums;
using Testcontainers.PostgreSql;

namespace TagerAI.API.IntegrationTests;

public sealed class MultiChannelInboxFixture : IAsyncLifetime
{
    public static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid OtherTenantId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid UserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid ChannelAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid ChannelBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid ForeignChannelId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    public static readonly Guid ConversationAId = Guid.Parse("aaaaaaaa-1111-1111-1111-111111111111");
    public static readonly Guid ConversationBId = Guid.Parse("bbbbbbbb-2222-2222-2222-222222222222");
    public static readonly Guid ProductAId = Guid.Parse("dddddddd-1111-1111-1111-111111111111");
    public static readonly Guid ProductBId = Guid.Parse("dddddddd-2222-2222-2222-222222222222");

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("pgvector/pgvector:pg17")
        .WithDatabase("tagerai_integration")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    internal MultiChannelInboxFactory Factory { get; private set; } = null!;
    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        Factory = new MultiChannelInboxFactory(_postgres.GetConnectionString());
        Client = Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
        await SeedAsync(context, scope.ServiceProvider.GetRequiredService<ICurrentTenantAccessor>());
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await Factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    private static async Task SeedAsync(AppDbContext context, ICurrentTenantAccessor tenantAccessor)
    {
        context.Users.Add(new ApplicationUser
        {
            Id = UserId,
            Name = "Integration Agent",
            UserName = "integration-agent@example.com",
            NormalizedUserName = "INTEGRATION-AGENT@EXAMPLE.COM",
            Email = "integration-agent@example.com",
            NormalizedEmail = "INTEGRATION-AGENT@EXAMPLE.COM"
        });
        context.Tenants.AddRange(
            new Tenant { Id = TenantId, StoreName = "Unified Store", Slug = "unified-store" },
            new Tenant { Id = OtherTenantId, StoreName = "Other Store", Slug = "other-store" });
        await context.SaveChangesAsync();

        using (tenantAccessor.UseTenant(TenantId, UserId, "owner"))
        {
            var channelA = Channel(ChannelAId, TenantId, "ig-a", "store_alpha", ChannelStatuses.Connected);
            var channelB = Channel(ChannelBId, TenantId, "ig-b", "store_beta", ChannelStatuses.Expired);
            var customerA = Customer(Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001"), TenantId, "Shared Customer");
            var customerB = Customer(Guid.Parse("bbbbbbbb-0000-0000-0000-000000000002"), TenantId, "Shared Customer");
            context.AddRange(channelA, channelB, customerA, customerB);
            context.Conversations.AddRange(
                Conversation(ConversationAId, TenantId, customerA.Id, channelA.Id, "shared-thread", 2, "From alpha"),
                Conversation(ConversationBId, TenantId, customerB.Id, channelB.Id, "shared-thread", 5, "From beta"));
            context.Messages.AddRange(
                Message(Guid.Parse("aaaaaaaa-9999-9999-9999-999999999999"), TenantId, ConversationAId, "same-provider-id"),
                Message(Guid.Parse("bbbbbbbb-9999-9999-9999-999999999999"), TenantId, ConversationBId, "same-provider-id"));
            var productA = Product(ProductAId, "Blue Jacket", 1200m);
            var productB = Product(ProductBId, "Red Dress", 900m);
            context.Products.AddRange(productA, productB);
            context.ProductVariants.AddRange(
                Variant(Guid.Parse("eeeeeeee-1111-1111-1111-111111111111"), ProductAId, "https://cdn.example.test/jacket.jpg"),
                Variant(Guid.Parse("eeeeeeee-2222-2222-2222-222222222222"), ProductBId, "https://cdn.example.test/dress.jpg"));
            await context.SaveChangesAsync();
        }

        using (tenantAccessor.UseTenant(OtherTenantId, UserId, "owner"))
        {
            context.Channels.Add(Channel(
                ForeignChannelId,
                OtherTenantId,
                "ig-foreign",
                "foreign_store",
                ChannelStatuses.Connected));
            await context.SaveChangesAsync();
        }
    }

    private static Channel Channel(Guid id, Guid tenantId, string externalId, string displayName, string status) => new()
    {
        Id = id,
        TenantId = tenantId,
        Type = ChannelTypes.Instagram,
        ExternalAccountId = externalId,
        DisplayName = displayName,
        AccessToken = "v1.integration-test-token",
        Status = status,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    private static Customer Customer(Guid id, Guid tenantId, string name) => new()
    {
        Id = id,
        TenantId = tenantId,
        Name = name,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    private static Conversation Conversation(
        Guid id,
        Guid tenantId,
        Guid customerId,
        Guid channelId,
        string threadId,
        int unread,
        string preview) => new()
        {
            Id = id,
            TenantId = tenantId,
            CustomerId = customerId,
            ChannelId = channelId,
            ChannelType = ChannelTypes.Instagram,
            InstagramThreadId = threadId,
            CustomerName = "Shared Customer",
            CustomerChannelHandle = "customer-1",
            UnreadCount = unread,
            LastMessagePreview = preview,
            LastMessageAt = DateTimeOffset.UtcNow,
            Status = ConversationStatuses.Open,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

    private static Message Message(Guid id, Guid tenantId, Guid conversationId, string providerId) => new()
    {
        Id = id,
        TenantId = tenantId,
        ConversationId = conversationId,
        ChannelMessageId = providerId,
        Content = "Hello",
        ContentType = MessageContentTypes.Text,
        SenderType = MessageSenderTypes.Agent,
        DeliveryStatus = MessageDeliveryStatuses.Sent,
        CreatedAt = DateTimeOffset.UtcNow
    };

    private static Product Product(Guid id, string name, decimal price) => new()
    {
        Id = id,
        TenantId = TenantId,
        Name = name,
        BasePrice = price,
        Status = ProductStatuses.Active,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    private static ProductVariant Variant(Guid id, Guid productId, string imageUrl) => new()
    {
        Id = id,
        TenantId = TenantId,
        ProductId = productId,
        Price = 1m,
        Status = ProductStatuses.Active,
        Images = [new VariantImage { Url = imageUrl, IsPrimary = true, SortOrder = 0 }],
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}
