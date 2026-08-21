using TagerAI.BLL.DTOs.Channels;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Channels;

internal static class InboxMapper
{
    public static ConversationSummaryDto ToSummary(Conversation conversation, Channel channel)
    {
        var customerName = string.IsNullOrWhiteSpace(conversation.Customer.Name)
            ? conversation.Customer.Channels
                .FirstOrDefault(customerChannel => customerChannel.ChannelType == conversation.ChannelType &&
                    customerChannel.ExternalChannelId == conversation.CustomerChannelHandle)
                ?.Username ?? conversation.CustomerChannelHandle ?? "Unknown customer"
            : conversation.Customer.Name;

        return new ConversationSummaryDto(
            conversation.Id,
            conversation.CustomerId,
            customerName,
            conversation.CustomerChannelHandle ?? string.Empty,
            conversation.Customer.Channels
                .FirstOrDefault(channel => channel.ChannelType == conversation.ChannelType &&
                    channel.ExternalChannelId == conversation.CustomerChannelHandle)
                ?.ProfilePictureUrl,
            channel.Id,
            channel.Type,
            channel.DisplayName,
            channel.ExternalAccountId,
            channel.Status,
            conversation.LastMessagePreview,
            conversation.LastMessageAt,
            conversation.UnreadCount,
            conversation.Status,
            conversation.AssignedTo,
            conversation.TagRelations
                .Select(r => new ConversationTagSummaryDto(
                    r.Tag.Id,
                    r.Tag.Name,
                    r.Tag.Color,
                    r.Tag.IsSystem,
                    r.Source,
                    r.AiConfidence))
                .ToList()
        );
    }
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
