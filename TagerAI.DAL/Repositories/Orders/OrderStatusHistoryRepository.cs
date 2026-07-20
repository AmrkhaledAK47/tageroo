using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Orders;

public class OrderStatusHistoryRepository : IOrderStatusHistoryRepository
{
    private readonly AppDbContext _context;

    public OrderStatusHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderStatusHistory>> GetByOrderIdAsync(Guid orderId, Guid tenantId)
    {
        return await _context.OrderStatusHistories
            .Where(h => h.OrderId == orderId && h.TenantId == tenantId)
            .OrderByDescending(h => h.CreatedAt)
            .Include(h => h.ChangedByUser)
            .ToListAsync();
    }

    public async Task AddAsync(OrderStatusHistory history)
    {
        await _context.OrderStatusHistories.AddAsync(history);
    }
}
