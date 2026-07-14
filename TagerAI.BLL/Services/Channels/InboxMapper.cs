using TagerAI.BLL.DTOs.Channels;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Channels;

internal static class InboxMapper
{
    public static ConversationSummaryDto ToSummary(Conversation conversation) => new()
    {
        Id = conversation.Id,
        CustomerId = conversation.CustomerId,
        CustomerName = conversation.CustomerName,
        CustomerHandle = conversation.CustomerChannelHandle,
        ChannelType = conversation.ChannelType,
        LastMessagePreview = conversation.LastMessagePreview,
        LastMessageAt = conversation.LastMessageAt,
        UnreadCount = conversation.UnreadCount,
        Status = conversation.Status,
        AssignedTo = conversation.AssignedTo
    };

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
