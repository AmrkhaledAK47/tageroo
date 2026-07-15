using TagerAI.BLL.DTOs.Channels;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Channels;

internal static class InboxMapper
{
    public static ConversationSummaryDto ToSummary(Conversation conversation, Channel channel) => new()
    {
        Id = conversation.Id,
        CustomerId = conversation.CustomerId,
        CustomerName = conversation.CustomerName,
        CustomerHandle = conversation.CustomerChannelHandle,
        ChannelId = channel.Id,
        ChannelType = conversation.ChannelType,
        ChannelDisplayName = EffectiveDisplayName(channel),
        ChannelExternalAccountId = channel.ExternalAccountId,
        ChannelStatus = channel.Status,
        LastMessagePreview = conversation.LastMessagePreview,
        LastMessageAt = conversation.LastMessageAt,
        UnreadCount = conversation.UnreadCount,
        Status = conversation.Status,
        AssignedTo = conversation.AssignedTo
    };

    public static string EffectiveDisplayName(Channel channel) =>
        string.IsNullOrWhiteSpace(channel.DisplayName)
            ? channel.ExternalAccountId
            : channel.DisplayName;

    public static MessageDto ToMessage(Message message) => new()
    {
        Id = message.Id,
        ConversationId = message.ConversationId,
        ClientMessageId = message.ClientMessageId,
        SenderType = message.SenderType,
        SenderId = message.SenderId,
        Content = message.Content,
        ContentType = message.ContentType,
        DeliveryStatus = message.DeliveryStatus,
        AiGenerated = message.AiGenerated,
        LastError = message.LastError,
        CreatedAt = message.CreatedAt
    };
}
