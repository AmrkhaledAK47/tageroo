using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Orders;

public interface IOrderStatusHistoryRepository
{
    /// <summary>
    /// Returns the full status history for an order, ordered newest first,
    /// with the ChangedByUser navigation property loaded.
    /// Read-only (no tracking).
    /// </summary>
    Task<List<OrderStatusHistory>> GetByOrderIdAsync(Guid orderId, Guid tenantId);

    /// <summary>
    /// Stages a new history record for insertion. Does not call SaveChanges.
    /// </summary>
    Task AddAsync(OrderStatusHistory history);
}
