namespace TagerAI.BLL.DTOs.Channels;

public class SendMessageRequest
{
    public Guid ClientMessageId { get; set; }

    public string? Content { get; set; }

    public List<Guid> ProductIds { get; set; } = [];
}
