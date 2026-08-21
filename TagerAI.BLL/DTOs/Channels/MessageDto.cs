namespace TagerAI.BLL.DTOs.Channels;

public sealed class MessageDto
{
    public Guid Id { get; init; }
    public Guid ConversationId { get; init; }
    public Guid? ClientMessageId { get; init; }
    public string SenderType { get; init; } = null!;
    public Guid? SenderId { get; init; }
    public string Content { get; init; } = null!;
    public string ContentType { get; init; } = null!;
    public string DeliveryStatus { get; init; } = null!;
    public bool AiGenerated { get; init; }
    public string? LastError { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public IReadOnlyList<MessageProductAttachmentDto> ProductAttachments { get; init; } = [];
    public IReadOnlyList<MessageDeliveryPartDto> DeliveryParts { get; init; } = [];
}
