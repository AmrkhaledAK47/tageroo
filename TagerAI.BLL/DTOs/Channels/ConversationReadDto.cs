namespace TagerAI.BLL.DTOs.Channels;

public sealed class ConversationReadDto
{
    public Guid ConversationId { get; init; }
    public int TotalUnreadCount { get; init; }
}
