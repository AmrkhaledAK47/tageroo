using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Orders;

public interface IOrderDraftRepository
{
    /// <summary>
    /// Returns the draft for a conversation with its Conversation + Customer navigations.
    /// Returns null if none exists yet. No row lock.
    /// </summary>
    Task<OrderDraft?> GetByConversationIdAsync(Guid conversationId, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the Conversation (with Customer navigation) for the given conversation.
    /// </summary>
    Task<Conversation?> GetConversationWithCustomerAsync(Guid conversationId, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the Conversation (no navigation properties) for the given conversation.
    /// </summary>
    Task<Conversation?> GetConversationAsync(Guid conversationId, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Acquires a row-level write lock on the draft row (FOR UPDATE).
    /// Must be called inside an explicit database transaction.
    /// Returns null if no draft exists.
    /// </summary>
    Task<OrderDraft?> GetForUpdateAsync(Guid conversationId, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stages a new draft for insertion. Does not call SaveChanges.
    /// </summary>
    Task AddAsync(OrderDraft draft, CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a database-level transaction and returns the disposable transaction object.
    /// </summary>
    Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves all pending changes in the current DbContext unit.
    /// </summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
