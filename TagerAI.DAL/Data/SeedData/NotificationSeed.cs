using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Notifications.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class NotificationSeed
{
    public static readonly Notification[] Data =
    [
        Notification("n-a-1", "tenant-a", "a-agent-1", NotificationTypes.NewOrder, "New order", "ORD-2026-001 needs review.", NotificationEntityTypes.Order, "a-order-1", false),
        Notification("n-a-2", "tenant-a", "a-owner", NotificationTypes.LowStock, "Low stock", "Black dress M is below threshold.", NotificationEntityTypes.ProductVariant, "a-var-black-dress-black", false),
        Notification("n-a-3", "tenant-a", "a-agent-1", NotificationTypes.FollowUpNeeded, "Follow up", "Menna has high unread count.", NotificationEntityTypes.Conversation, "a-conv-2", true),
        Notification("n-a-4", "tenant-a", "a-owner", NotificationTypes.OrderStatusChange, "Order shipped", "ORD-2026-005 shipped.", NotificationEntityTypes.Order, "a-order-5", true),
        Notification("n-b-1", "tenant-b", "b-owner", NotificationTypes.ChannelDisconnected, "Reconnect Instagram", "Instagram token expired.", NotificationEntityTypes.Channel, "b-channel", false)
    ];

    private static Notification Notification(string id, string tenant, string user, string type, string title, string message, string entityType, string entity, bool read) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        UserId = SeedIds.Id(user),
        Type = type,
        Title = title,
        Message = message,
        EntityType = entityType,
        EntityId = SeedIds.Id(entity),
        IsRead = read,
        CreatedAt = SeedIds.UpdatedAt.AddHours(-1)
    };
}
