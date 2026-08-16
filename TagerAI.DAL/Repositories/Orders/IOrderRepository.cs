using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders;
using TagerAI.DAL.Data.Models.Orders.Enums;

namespace TagerAI.DAL.Repositories.Orders;

public interface IOrderRepository
{
    /// <summary>
    /// Returns a filtered, paginated list of orders with Customer navigation loaded.
    /// Read-only (no tracking).
    /// </summary>
    Task<(List<Order> Items, int TotalCount)> GetPagedAsync(
        Guid tenantId,
        string? status,
        string? dateFilter,
        string? search,
        int pageNumber,
        int pageSize);

    /// <summary>
    /// Returns a single order with Customer, OrderItems, and StatusHistory (including ChangedByUser) loaded.
    /// Read-only (no tracking).
    /// </summary>
    Task<Order?> GetByIdWithDetailsAsync(Guid orderId, Guid tenantId);

    /// <summary>
    /// Returns a single order with Customer and OrderItems loaded for editing.
    /// Tracked so the caller may mutate it in the same unit of work.
    /// </summary>
    Task<Order?> GetByIdWithItemsAsync(Guid orderId, Guid tenantId);

    /// <summary>
    /// Returns a single order (no navigation properties).
    /// Tracked so the caller may mutate CurrentState / UpdatedAt.
    /// </summary>
    Task<Order?> GetByIdAsync(Guid orderId, Guid tenantId);

    /// <summary>
    /// Returns true if an order with the given id exists for the tenant.
    /// </summary>
    Task<bool> ExistsAsync(Guid orderId, Guid tenantId);

    /// <summary>
    /// Stages a new Order for insertion. Does not call SaveChanges.
    /// </summary>
    Task AddAsync(Order order);

    /// <summary>
    /// Removes items from the OrderItems set. Does not call SaveChanges.
    /// </summary>
    void RemoveItems(IEnumerable<OrderItem> items);

    /// <summary>
    /// Stages new OrderItems for insertion. Does not call SaveChanges.
    /// </summary>
    Task AddItemsAsync(IEnumerable<OrderItem> items);

    /// <summary>
    /// Stages a Customer update. Does not call SaveChanges.
    /// </summary>
    void UpdateCustomer(Customer customer);

    /// <summary>
    /// Marks an order for hard deletion. Does not call SaveChanges.
    /// </summary>
    void Delete(Order order);

    /// <summary>
    /// Saves all pending changes in the current DbContext unit.
    /// </summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
<<<<<<< HEAD
    Task AddAsync(OrderTracking track);
    Task<OrderTracking?> GetByOrderTrackIdAsync(Guid orderId);
    Task<Order?> GetByOrderIdAsync(Guid orderId);

    Task<bool> UpdateOrderTrackingStatusAsync(Guid orderId, StatusOptions newStatus);

=======

    Task<List<Order>> GetByCustomerIdAsync(Guid tenantId, Guid customerId, int take, CancellationToken cancellationToken = default);
>>>>>>> dev
}
