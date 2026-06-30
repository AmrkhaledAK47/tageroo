namespace TagerAI.BLL.DTOs.Channels;

public class NewMessageNotification
{
    public Guid ConversationId { get; set; }

    public Guid MessageId { get; set; }

    public string SenderType { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public DateTimeOffset Timestamp { get; set; }

    public string? CustomerName { get; set; }

    public int UnreadCount { get; set; }
}
