namespace TagerAI.BLL.DTOs.Channels;

public sealed class ConversationReadDto
{
    public Guid ConversationId { get; init; }
    public Guid ChannelId { get; init; }
    public int TotalUnreadCount { get; init; }
    public int ChannelUnreadCount { get; init; }
}
