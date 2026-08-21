namespace TagerAI.BLL.DTOs.Channels;

public sealed class ReceiveMessageEventDto
{
    public MessageDto Message { get; init; } = null!;
    public ConversationSummaryDto Conversation { get; init; } = null!;
    public int TotalUnreadCount { get; init; }
    public int ChannelUnreadCount { get; init; }
}
