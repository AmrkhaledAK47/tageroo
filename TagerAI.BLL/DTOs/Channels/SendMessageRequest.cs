namespace TagerAI.BLL.DTOs.Channels;

public class SendMessageRequest
{
    public Guid ClientMessageId { get; set; }

    /// <summary>Content to send. Plain text only for MVP.</summary>
    public string Content { get; set; } = null!;
}
