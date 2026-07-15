namespace TagerAI.BLL.DTOs.Channels;

public sealed class MessageStatusUpdateDto
{
    public string ExternalAccountId { get; init; } = null!;
    public string? SenderExternalId { get; init; }
    public List<string> ChannelMessageIds { get; init; } = [];
    public string DeliveryStatus { get; init; } = null!;
    public DateTimeOffset Timestamp { get; init; }
}
