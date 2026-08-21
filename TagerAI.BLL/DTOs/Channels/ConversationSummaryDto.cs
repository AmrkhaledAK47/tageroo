namespace TagerAI.BLL.DTOs.Channels;

public record ConversationSummaryDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string CustomerHandle,
    string? CustomerProfilePictureUrl,
    Guid ChannelId,
    string ChannelType,
    string ChannelDisplayName,
    string ChannelExternalAccountId,
    string ChannelStatus,
    string LastMessagePreview,
    DateTimeOffset ? LastMessageAt,
    int UnreadCount,
    string Status,
    Guid? AssignedTo,
    List<ConversationTagSummaryDto> Tags // new
);

public record ConversationTagSummaryDto(
    Guid Id,
    string Name,
    string Color,
    bool IsSystem,
    string Source,
    decimal? Confidence
);
