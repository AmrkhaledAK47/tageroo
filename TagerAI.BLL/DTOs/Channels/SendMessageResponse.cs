namespace TagerAI.BLL.DTOs.Channels;

public class SendMessageResponse
{
    public Guid MessageId { get; set; }

    public Guid? ClientMessageId { get; set; }

    public string DeliveryStatus { get; set; } = null!;

    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }

    public MessageDto Message { get; set; } = null!;
}
