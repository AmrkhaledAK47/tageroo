namespace TagerAI.DAL.Data.Models.Notifications.Enums;

public static class NotificationTypes
{
    public const string NewOrder = "new_order";
    public const string LowStock = "low_stock";
    public const string FollowUpNeeded = "follow_up_needed";
    public const string OrderStatusChange = "order_status_change";
    public const string ChannelDisconnected = "channel_disconnected";
    public const string AiNeedsAttention = "ai_needs_attention";
}
