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
        CreatedAt = message.CreatedAt,
        ProductAttachments = message.ProductAttachments
            .OrderBy(item => item.SortOrder)
            .Select(item => new MessageProductAttachmentDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Price = item.Price,
                CurrencyCode = item.CurrencyCode,
                ImageUrl = item.ImageUrl,
                ProductUrl = item.ProductUrl,
                SortOrder = item.SortOrder,
                CreatedAt = item.CreatedAt
            })
            .ToList(),
        DeliveryParts = message.Dispatches
            .OrderBy(item => item.CreatedAt)
            .Select(item => new MessageDeliveryPartDto
            {
                Id = item.Id,
                Kind = item.Kind,
                ProviderMessageId = item.ProviderMessageId,
                DeliveryStatus = item.Status,
                AttemptCount = item.AttemptCount,
                ErrorMessage = item.LastError,
                CreatedAt = item.CreatedAt,
                UpdatedAt = item.UpdatedAt
            })
            .ToList()
    };
}
