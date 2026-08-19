using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders;
using TagerAI.DAL.Data.Models.Orders.Enums;

namespace TagerAI.DAL.Repositories.Orders;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Order> Items, int TotalCount)> GetPagedAsync(
        Guid tenantId,
        string? status,
        string? dateFilter,
        string? search,
        int pageNumber,
        int pageSize)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Where(o => o.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(o => o.OrderNumber.ToLower().Contains(s) || o.Customer.Name!.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            status = status.Trim().ToLowerInvariant();
            query = query.Where(o => o.CurrentState.ToLower() == status);
        }

        if (!string.IsNullOrWhiteSpace(dateFilter))
        {
            var now = DateTimeOffset.UtcNow;
            var today = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.Zero);
            var dateLower = dateFilter.ToLowerInvariant();

            if (dateLower == "today")
            {
                query = query.Where(o => o.CreatedAt >= today);
            }
            else if (dateLower == "yesterday")
            {
                var yesterday = today.AddDays(-1);
                query = query.Where(o => o.CreatedAt >= yesterday && o.CreatedAt < today);
            }
            else if (dateLower == "thisweek")
            {
                var startOfWeek = today.AddDays(-(int)now.DayOfWeek);
                query = query.Where(o => o.CreatedAt >= startOfWeek);
            }
            else if (dateLower == "lastweek")
            {
                var startOfLastWeek = today.AddDays(-(int)now.DayOfWeek - 7);
                var endOfLastWeek = today.AddDays(-(int)now.DayOfWeek);
                query = query.Where(o => o.CreatedAt >= startOfLastWeek && o.CreatedAt < endOfLastWeek);
            }
            else if (dateLower == "month" || dateLower == "thismonth")
            {
                var startOfMonth = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
                query = query.Where(o => o.CreatedAt >= startOfMonth);
            }
            else if (dateLower == "lastmonth")
            {
                var startOfMonth = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
                var startOfLastMonth = startOfMonth.AddMonths(-1);
                query = query.Where(o => o.CreatedAt >= startOfLastMonth && o.CreatedAt < startOfMonth);
            }
            else if (dateLower == "thisyear")
            {
                var startOfYear = new DateTimeOffset(now.Year, 1, 1, 0, 0, 0, TimeSpan.Zero);
                query = query.Where(o => o.CreatedAt >= startOfYear);
            }
            else if (dateLower == "lastyear")
            {
                var startOfLastYear = new DateTimeOffset(now.Year - 1, 1, 1, 0, 0, 0, TimeSpan.Zero);
                var startOfThisYear = new DateTimeOffset(now.Year, 1, 1, 0, 0, 0, TimeSpan.Zero);
                query = query.Where(o => o.CreatedAt >= startOfLastYear && o.CreatedAt < startOfThisYear);
            }
        }

        var totalCount = await query.CountAsync();

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (orders, totalCount);
    }

    public async Task<Order?> GetByIdWithDetailsAsync(Guid orderId, Guid tenantId)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .Include(o => o.StatusHistory)
                .ThenInclude(h => h.ChangedByUser)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId);
    }

    public async Task<Order?> GetByIdWithItemsAsync(Guid orderId, Guid tenantId)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId);
    }
    public async Task<List<Order>> GetByCustomerIdAsync(
    Guid tenantId, Guid customerId, int take, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Where(o => o.TenantId == tenantId && o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(Guid orderId, Guid tenantId)
    {
        return await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId);
    }

    public async Task<bool> ExistsAsync(Guid orderId, Guid tenantId)
    {
        return await _context.Orders
            .AnyAsync(o => o.Id == orderId && o.TenantId == tenantId);
    }

    public async Task AddAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
    }

    public void RemoveItems(IEnumerable<OrderItem> items)
    {
        _context.OrderItems.RemoveRange(items);
    }

    public async Task AddItemsAsync(IEnumerable<OrderItem> items)
    {
        await _context.OrderItems.AddRangeAsync(items);
    }

    public void UpdateCustomer(Customer customer)
    {
        _context.Customers.Update(customer);
    }

    public void Delete(Order order)
    {
        _context.Orders.Remove(order);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task AddAsync(OrderTracking track)
    {
        await _context.OrderTrackings.AddAsync(track);
    }
    public async Task<OrderTracking?> GetByOrderTrackIdAsync(Guid orderId)
    {
        return await _context.Set<OrderTracking>()
            .FirstOrDefaultAsync(t => t.OrderId == orderId);
    }

    public async Task<Order?> GetByOrderIdAsync(Guid orderId)
    {
        return await _context.Orders
                        .IgnoreQueryFilters()
                        .Include(o => o.StatusHistory)
                        .ThenInclude(h => h.ChangedByUser)
                        .FirstOrDefaultAsync(t => t.Id == orderId);

    }
    public async Task<bool> UpdateOrderTrackingStatusAsync(Guid orderId, StatusOptions newStatus)
    {
        var tracking = await GetByOrderTrackIdAsync(orderId);
        if (tracking is null)
            return false;

        tracking.status = newStatus;
        tracking.UpdatedAt = DateTimeOffset.UtcNow;

        return true;
    }
}
