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
            .Include(o => o.OrderItems)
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

        // 5. Deduct Stock if transitioning from Received (Manual) to Confirmed
        if (fromStatus == OrderStates.Received && toStatus == OrderStates.Confirmed)
        {
            var ownerQuery = _context.TenantMemberships
                .Where(m => m.TenantId == tenantId && m.Role == "owner" && m.Status == "active")
                .Select(m => m.UserId)
                .Take(1);

            Guid? ownerId = await ownerQuery.FirstOrDefaultAsync();

            foreach (var item in order.OrderItems)
            {
                if (item.ProductVariantSizeStockId.HasValue)
                {
                    var sizeStock = await _context.ProductVariantSizeStocks
                        .Include(s => s.ProductVariant)
                        .ThenInclude(v => v.Product)
                        .FirstOrDefaultAsync(s => s.Id == item.ProductVariantSizeStockId.Value);

                    if (sizeStock != null)
                    {
                        if (sizeStock.StockQuantity < item.Quantity)
                        {
                            return GeneralResult<OrderStatusResponseDto>.Fail(
                                Errors.Validation(
                                    $"Cannot confirm order: Insufficient stock for {sizeStock.ProductVariant.Product.Name} - {sizeStock.SizeLabel}.",
                                    "InsufficientStock"));
                        }

                        sizeStock.StockQuantity -= item.Quantity;

                        if (ownerId.HasValue && sizeStock.StockQuantity <= sizeStock.ProductVariant.LowStockThreshold)
                        {
                            var notification = new Notification
                            {
                                Id = Guid.NewGuid(),
                                TenantId = tenantId,
                                UserId = ownerId.Value,
                                Type = "low_stock",
                                Title = sizeStock.StockQuantity == 0 ? "Out of Stock" : "Low Stock Alert",
                                Message = $"{sizeStock.ProductVariant.Product.Name} ({sizeStock.SizeLabel}) stock has reached {sizeStock.StockQuantity}.",
                                EntityType = "ProductVariant",
                                EntityId = sizeStock.ProductVariantId,
                                IsRead = false,
                                CreatedAt = now
                            };
                            await _context.Notifications.AddAsync(notification);
                        }
                    }
                }
            }
        }

        // 5.5 Restore Stock if transitioning into Cancelled from a state where stock was already deducted
        var deductedStates = new HashSet<string> { 
            OrderStates.Confirmed.ToLowerInvariant(), 
            OrderStates.Preparing.ToLowerInvariant(), 
            OrderStates.Ready.ToLowerInvariant(), 
            OrderStates.Shipped.ToLowerInvariant(), 
            OrderStates.Delivered.ToLowerInvariant() 
        };

        if (toStatus == OrderStates.Cancelled.ToLowerInvariant() && deductedStates.Contains(fromStatus))
        {
            foreach (var item in order.OrderItems)
            {
                if (item.ProductVariantSizeStockId.HasValue)
                {
                    var sizeStock = await _context.ProductVariantSizeStocks
                        .FirstOrDefaultAsync(s => s.Id == item.ProductVariantSizeStockId.Value);

                    if (sizeStock != null)
                    {
                        sizeStock.StockQuantity += item.Quantity;
                    }
                }
            }
        }

        // 6. Update order status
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

        // 7. Single SaveChanges — both order update, stock deduction, notifications, and history insert in one transaction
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
