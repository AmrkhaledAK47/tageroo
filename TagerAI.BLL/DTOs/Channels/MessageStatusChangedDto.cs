namespace TagerAI.BLL.DTOs.Channels;

public sealed class MessageStatusChangedDto
{
    public Guid MessageId { get; init; }
    public Guid ConversationId { get; init; }
    public Guid ChannelId { get; init; }
    public string DeliveryStatus { get; init; } = null!;
    public DateTimeOffset ChangedAt { get; init; }
}
