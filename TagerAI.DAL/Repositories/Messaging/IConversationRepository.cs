using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IConversationRepository
{
    /// <summary>
    /// Gets a conversation by its identifier within the specified tenant.
    /// </summary>
    Task<Conversation?> GetByIdAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);

    Task<Conversation?> GetDetailsAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a conversation by its Instagram thread identifier on the specified tenant channel.
    /// </summary>
    Task<Conversation?> GetByInstagramThreadIdAsync(
        Guid tenantId,
        Guid channelId,
        string instagramThreadId,
        CancellationToken cancellationToken = default);

   
    /// <summary>
    /// Gets the most recent open conversation for a customer on a specific channel.
    /// Used as fallback when InstagramThreadId is null.
    /// </summary>
    Task<Conversation?> GetByCustomerAndChannelAsync(Guid tenantId, Guid customerId, Guid channelId);

    /// <summary>
    /// Gets a paged inbox for the specified tenant, ordered by most recent message first.
    /// </summary>
    Task<(List<Conversation> Items, int TotalCount)> GetInboxAsync(
        Guid tenantId,
        Guid? channelId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(int TotalUnreadCount, int ChannelUnreadCount)> GetUnreadCountsAsync(
        Guid tenantId,
        Guid? channelId,
        CancellationToken cancellationToken = default);

    Task<bool> MarkReadAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a conversation to the current unit of work.
    /// </summary>
    Task<Conversation> CreateAsync(Conversation conversation);

    /// <summary>
    /// Marks a conversation for update in the current unit of work.
    /// </summary>
    Task UpdateAsync(Conversation conversation);

    /// <summary>
    /// Increments the unread count for a conversation in the current unit of work.
    /// </summary>
    Task<int> IncrementUnreadCountAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the last message preview and timestamp for a conversation in the current unit of work.
    /// </summary>
    Task UpdateLastMessageAsync(Guid tenantId, Guid conversationId, string preview, DateTime timestamp, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a conversation with Customer, Channel, and TagRelations→Tag eager-loaded.
    /// Used by the post-send SignalR push, which needs all three navigations for InboxMapper.ToSummary.
    /// </summary>
    Task<Conversation?> GetForSignalRPushAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);

    Task<(List<Conversation> Items, int TotalCount)> GetInboxAsync(
        Guid tenantId, Guid? channelId, List<Guid>? tagIds, int pageNumber, int pageSize, CancellationToken cancellationToken);

    Task<List<Guid>> GetActiveConversationIdsSinceAsync(
    Guid tenantId,
    DateTimeOffset since,
    CancellationToken cancellationToken = default);

}
