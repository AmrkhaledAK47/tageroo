using Microsoft.EntityFrameworkCore;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Orders;

public class OrderStatusService : IOrderStatusService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppDbContext _context;

    // State machine: each state maps to its allowed next states
    private static readonly Dictionary<string, HashSet<string>> AllowedTransitions = new()
    {
        [OrderStates.Received] = new() { OrderStates.Confirmed, OrderStates.Cancelled },
        [OrderStates.Confirmed] = new() { OrderStates.Preparing, OrderStates.Cancelled },
        [OrderStates.Preparing] = new() { OrderStates.Ready, OrderStates.Cancelled },
        [OrderStates.Ready] = new() { OrderStates.Shipped, OrderStates.Cancelled },
        [OrderStates.Shipped] = new() { OrderStates.Delivered, OrderStates.Cancelled },
        [OrderStates.Delivered] = new() { OrderStates.Complete },
        [OrderStates.Complete] = new(),   // terminal
        [OrderStates.Cancelled] = new(),  // terminal
    };

    public OrderStatusService(IUnitOfWork unitOfWork, AppDbContext context)
    {
        _unitOfWork = unitOfWork;
        _context = context;
    }

    public async Task<GeneralResult<OrderStatusResponseDto>> UpdateStatusAsync(
        Guid orderId, UpdateOrderStatusDto dto, Guid tenantId, Guid userId, string tenantRole)
    {
        if (tenantRole?.Trim().ToLowerInvariant() == TenantRoles.Viewer.ToLowerInvariant())
            return GeneralResult<OrderStatusResponseDto>.Fail(
                new Error("Forbidden", "ForbiddenRole", "You do not have permission to change order status."));

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId);

        if (order == null)
            return GeneralResult<OrderStatusResponseDto>.Fail(
                Errors.NotFound("Order not found.", "OrderNotFound"));

        var fromStatus = order.CurrentState.Trim().ToLowerInvariant();
        var toStatus = dto.ToStatus?.Trim().ToLowerInvariant() ?? string.Empty;

        if (fromStatus == toStatus)
            return GeneralResult<OrderStatusResponseDto>.Fail(
                Errors.Validation(
                    $"Order is already in '{fromStatus}' state.",
                    "SameStatus"));

        if (!AllowedTransitions.TryGetValue(fromStatus, out var allowed) || !allowed.Contains(toStatus))
            return GeneralResult<OrderStatusResponseDto>.Fail(
                Errors.Validation(
                    $"Invalid status transition from '{fromStatus}' to '{toStatus}'.",
                    "InvalidStatusTransition"));

        // If cancelling, note is required
        if (toStatus == OrderStates.Cancelled && string.IsNullOrWhiteSpace(dto.Note))
            return GeneralResult<OrderStatusResponseDto>.Fail(
                Errors.Validation(
                    "A cancellation reason (note) is required when cancelling an order.",
                    "CancellationReasonRequired"));

        var now = DateTimeOffset.UtcNow;

        // 5. Update order status
        order.CurrentState = toStatus;
        order.UpdatedAt = now;

        // 6. Insert history row
        var historyEntry = new OrderStatusHistory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            OrderId = orderId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            ChangedBy = userId,
            ChangedByAi = false, // This endpoint is manual/human-triggered only
            Note = dto.Note,
            CreatedAt = now
        };

        await _unitOfWork.OrderStatusHistories.AddAsync(historyEntry);

        // 7. Single SaveChanges — both order update and history insert in one transaction
        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<OrderStatusResponseDto>.Ok(new OrderStatusResponseDto
        {
            OrderId = orderId,
            PreviousStatus = fromStatus,
            CurrentStatus = toStatus,
            ChangedAt = now,
            ChangedBy = userId
        });
    }

    public async Task<GeneralResult<List<OrderStatusHistoryDto>>> GetStatusHistoryAsync(
        Guid orderId, Guid tenantId)
    {
        // Verify order exists and belongs to this tenant
        var orderExists = await _context.Orders
            .AnyAsync(o => o.Id == orderId && o.TenantId == tenantId);

        if (!orderExists)
            return GeneralResult<List<OrderStatusHistoryDto>>.Fail(
                Errors.NotFound("Order not found.", "OrderNotFound"));

        var history = await _context.OrderStatusHistories
            .Where(h => h.OrderId == orderId && h.TenantId == tenantId)
            .OrderByDescending(h => h.CreatedAt)
            .Select(h => new OrderStatusHistoryDto
            {
                Id = h.Id,
                FromStatus = h.FromStatus,
                ToStatus = h.ToStatus,
                ChangedBy = h.ChangedBy,
                ChangedByName = h.ChangedByUser != null ? h.ChangedByUser.Name : null,
                ChangedByAi = h.ChangedByAi,
                Note = h.Note,
                CreatedAt = h.CreatedAt
            })
            .ToListAsync();

        return GeneralResult<List<OrderStatusHistoryDto>>.Ok(history);
    }
}
