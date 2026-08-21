namespace TagerAI.BLL.DTOs.Channels;

public sealed class ConversationDetailsDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string? CustomerName { get; init; }
    public string? CustomerHandle { get; init; }
    public string? CustomerProfilePictureUrl { get; init; }
    public DateTimeOffset? CustomerLastActiveAt { get; init; }
    public Guid ChannelId { get; init; }
    public string ChannelType { get; init; } = null!;
    public string ChannelDisplayName { get; init; } = null!;
    public string ChannelExternalAccountId { get; init; } = null!;
    public string ChannelStatus { get; init; } = null!;
    public int UnreadCount { get; init; }
    public string Status { get; init; } = null!;
    public Guid? AssignedTo { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
