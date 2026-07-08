namespace TagerAI.BLL.DTOs.Channels;

public class OutgoingMessageDto
{
    public string RecipientExternalId { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string ContentType { get; set; } = "text";
}
