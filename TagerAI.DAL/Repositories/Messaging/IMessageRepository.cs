using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IMessageRepository
{
    /// <summary>
    /// Checks whether a message already exists for the specified external channel message identifier.
    /// </summary>
    Task<bool> ExistsByChannelMessageIdAsync(Guid tenantId, string channelMessageId);

    /// <summary>
    /// Adds a message to the current unit of work.
    /// </summary>
    Task<Message> CreateAsync(Message message);

    /// <summary>
    /// Gets a paged conversation message history ordered oldest first for chat display.
    /// </summary>
    Task<List<Message>> GetByConversationAsync(Guid tenantId, Guid conversationId, int page, int pageSize);

    /// <summary>
    /// Updates a message delivery status in the current unit of work.
    /// </summary>
    Task UpdateDeliveryStatusAsync(Guid tenantId, Guid messageId, string deliveryStatus);
}
