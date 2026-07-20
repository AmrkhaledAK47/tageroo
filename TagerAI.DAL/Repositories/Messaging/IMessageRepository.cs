using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IMessageRepository
{
    /// <summary>
    /// Checks whether a message already exists for the specified external channel message identifier.
    /// </summary>
    Task<bool> ExistsByChannelMessageIdAsync(Guid tenantId, Guid conversationId, string channelMessageId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a message to the current unit of work.
    /// </summary>
    Task<Message> CreateAsync(Message message);

    /// <summary>
    /// Gets a paged conversation message history ordered oldest first for chat display.
    /// </summary>
    Task<List<Message>> GetByConversationAsync(Guid tenantId, Guid conversationId, int page, int pageSize);

    Task<(List<Message> Items, bool HasMore)> GetByConversationBeforeAsync(Guid tenantId, Guid conversationId, DateTimeOffset? beforeCreatedAt, Guid? beforeId, int pageSize, CancellationToken cancellationToken = default);

    Task<Message?> GetByIdAsync(Guid tenantId, Guid messageId, CancellationToken cancellationToken = default);

    Task<Message?> GetByClientMessageIdAsync(Guid tenantId, Guid clientMessageId, CancellationToken cancellationToken = default);

    Task<Message?> GetByChannelMessageIdAsync(
        Guid tenantId,
        Guid channelId,
        string channelMessageId,
        CancellationToken cancellationToken = default);

    Task<MessageDispatch?> GetDispatchByProviderMessageIdAsync(
        Guid tenantId,
        Guid channelId,
        string providerMessageId,
        CancellationToken cancellationToken = default);

    Task<List<Message>> GetAgentMessagesBeforeAsync(Guid tenantId, Guid conversationId, DateTimeOffset timestamp, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a message delivery status in the current unit of work.
    /// </summary>
    Task UpdateDeliveryStatusAsync(Guid tenantId, Guid messageId, string deliveryStatus);
}
