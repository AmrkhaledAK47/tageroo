namespace TagerAI.BLL.DTOs.Channels;

public class IncomingMessageDto
{
    public string ChannelType { get; set; } = null!;

    public string ExternalAccountId { get; set; } = null!;

    public string SenderExternalId { get; set; } = null!;

    public string? SenderUsername { get; set; }

    public string? SenderDisplayName { get; set; }

    public string? SenderProfilePictureUrl { get; set; }

    public string? ThreadId { get; set; }

    public string ChannelMessageId { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string ContentType { get; set; } = "text";

    public DateTimeOffset Timestamp { get; set; }
}
