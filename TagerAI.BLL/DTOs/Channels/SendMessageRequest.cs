namespace TagerAI.BLL.DTOs.Channels;

public class SendMessageRequest
{
    /// <summary>Content to send. Plain text only for MVP.</summary>
    public string Content { get; set; } = null!;
}
