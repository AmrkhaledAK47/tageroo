namespace TagerAI.BLL.DTOs.Channels;

public sealed class UnreadCountDto
{
    public int TotalUnreadCount { get; init; }
    public Guid? ChannelId { get; init; }
    public int ChannelUnreadCount { get; init; }
}
