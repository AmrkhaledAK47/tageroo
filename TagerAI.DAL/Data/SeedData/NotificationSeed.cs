using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Notifications.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class NotificationSeed
{
    public static readonly List<Notification> Data = new()
    {
        // Tenant 1 (Fashion) Notifications
        new Notification
        {
            Id = DeterministicGuid.Create("t1-notif-1"),
            TenantId = TenantSeed.Tenant1Id,
            UserId = UserSeed.T1OwnerId,
            Type = NotificationTypes.NewOrder,
            Title = "New Order Received",
            Message = "Order ORD-UW-1001 has been received from Mohammad Al-Masri.",
            EntityType = NotificationEntityTypes.Order,
            EntityId = DeterministicGuid.Create("t1-order-1"),
            IsRead = false,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 12, 10, 0, TimeSpan.Zero)
        },
        new Notification
        {
            Id = DeterministicGuid.Create("t1-notif-2"),
            TenantId = TenantSeed.Tenant1Id,
            UserId = UserSeed.T1Agent1Id,
            Type = NotificationTypes.LowStock,
            Title = "Low Stock Warning",
            Message = "Classic Crewneck Tee (Black, L) is below the threshold of 5 remaining.",
            EntityType = NotificationEntityTypes.ProductVariant,
            EntityId = DeterministicGuid.Create("t1-variant-0-0"),
            IsRead = false,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 13, 0, 0, TimeSpan.Zero)
        },
        new Notification
        {
            Id = DeterministicGuid.Create("t1-notif-3"),
            TenantId = TenantSeed.Tenant1Id,
            UserId = UserSeed.T1Agent2Id,
            Type = NotificationTypes.FollowUpNeeded,
            Title = "Customer Follow-Up Required",
            Message = "Sarah Davidson has been waiting for a reply for over 15 minutes.",
            EntityType = NotificationEntityTypes.Conversation,
            EntityId = DeterministicGuid.Create("conv-" + "t1-customer-1"),
            IsRead = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 14, 5, 0, TimeSpan.Zero)
        },
        new Notification
        {
            Id = DeterministicGuid.Create("t1-notif-4"),
            TenantId = TenantSeed.Tenant1Id,
            UserId = UserSeed.T1OwnerId,
            Type = NotificationTypes.ChannelDisconnected,
            Title = "Instagram Channel Warning",
            Message = "Official Instagram channel token needs refresh within 7 days.",
            EntityType = NotificationEntityTypes.Channel,
            EntityId = ChannelSeed.T1InstagramChannelId,
            IsRead = false,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 15, 30, 0, TimeSpan.Zero)
        },

        // Tenant 2 (Accessories) Notifications
        new Notification
        {
            Id = DeterministicGuid.Create("t2-notif-1"),
            TenantId = TenantSeed.Tenant2Id,
            UserId = UserSeed.T2OwnerId,
            Type = NotificationTypes.NewOrder,
            Title = "New Order Received",
            Message = "Order ORD-EA-1002 has been received from Laila Khoury.",
            EntityType = NotificationEntityTypes.Order,
            EntityId = DeterministicGuid.Create("t2-order-2"),
            IsRead = false,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 12, 15, 0, TimeSpan.Zero)
        },
        new Notification
        {
            Id = DeterministicGuid.Create("t2-notif-2"),
            TenantId = TenantSeed.Tenant2Id,
            UserId = UserSeed.T2Agent1Id,
            Type = NotificationTypes.LowStock,
            Title = "Low Stock Warning",
            Message = "Silver Pendant Necklace (Silver, Default) stock is down to 2.",
            EntityType = NotificationEntityTypes.ProductVariant,
            EntityId = DeterministicGuid.Create("t2-variant-1-1"),
            IsRead = false,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 14, 0, 0, TimeSpan.Zero)
        },
        new Notification
        {
            Id = DeterministicGuid.Create("t2-notif-3"),
            TenantId = TenantSeed.Tenant2Id,
            UserId = UserSeed.T2Agent2Id,
            Type = NotificationTypes.FollowUpNeeded,
            Title = "Customer Follow-Up Required",
            Message = "Marcus Aurelius has pending items in cart, follow-up recommended.",
            EntityType = NotificationEntityTypes.Conversation,
            EntityId = DeterministicGuid.Create("conv-" + "t2-customer-1"),
            IsRead = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 15, 20, 0, TimeSpan.Zero)
        }
    };
}
