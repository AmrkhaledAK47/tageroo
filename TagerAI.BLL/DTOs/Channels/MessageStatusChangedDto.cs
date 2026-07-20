namespace TagerAI.BLL.DTOs.Channels;

public sealed class MessageStatusChangedDto
{
    public Guid MessageId { get; init; }
    public Guid ConversationId { get; init; }
    public Guid ChannelId { get; init; }
    public string DeliveryStatus { get; init; } = null!;
    public Guid? DeliveryPartId { get; init; }
    public string? DeliveryPartKind { get; init; }
    public string? DeliveryPartStatus { get; init; }
    public DateTimeOffset ChangedAt { get; init; }
}
