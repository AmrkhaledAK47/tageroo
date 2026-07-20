namespace TagerAI.BLL.DTOs.Channels;

public sealed class MessageDeliveryPartDto
{
    public Guid Id { get; init; }
    public string Kind { get; init; } = null!;
    public string? ProviderMessageId { get; init; }
    public string DeliveryStatus { get; init; } = null!;
    public int AttemptCount { get; init; }
    public string? ErrorMessage { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}
