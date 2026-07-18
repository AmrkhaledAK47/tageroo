namespace TagerAI.BLL.DTOs.Channels;

public sealed class ConversationSummaryDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string? CustomerName { get; init; }
    public string? CustomerHandle { get; init; }
    public Guid ChannelId { get; init; }
    public string ChannelType { get; init; } = null!;
    public string ChannelDisplayName { get; init; } = null!;
    public string ChannelExternalAccountId { get; init; } = null!;
    public string ChannelStatus { get; init; } = null!;
    public string? LastMessagePreview { get; init; }
    public DateTimeOffset? LastMessageAt { get; init; }
    public int UnreadCount { get; init; }
    public string Status { get; init; } = null!;
    public Guid? AssignedTo { get; init; }
}
