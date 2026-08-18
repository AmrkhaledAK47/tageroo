using Hangfire;
using Microsoft.Extensions.Logging;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.BLL.Jobs;
using TagerAI.BLL.Jobs.AiInsightsJob;
using TagerAI.BLL.Jobs.AiMemoryJob;
using TagerAI.BLL.Services.Notifications;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Orders;

public class OrderStatusService : IOrderStatusService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly INotificationService _notificationService;
    private readonly ILogger<OrderStatusService> _logger;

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

    // States where stock has already been deducted — restoring on cancel is required
    private static readonly HashSet<string> DeductedStates = new()
    {
        OrderStates.Confirmed.ToLowerInvariant(),
        OrderStates.Preparing.ToLowerInvariant(),
        OrderStates.Ready.ToLowerInvariant(),
        OrderStates.Shipped.ToLowerInvariant(),
        OrderStates.Delivered.ToLowerInvariant()
    };
    public OrderStatusService(
        IUnitOfWork unitOfWork, 
        IBackgroundJobClient backgroundJobClient,
        INotificationService notificationService,
        ILogger<OrderStatusService> logger)
    {
        _unitOfWork = unitOfWork;
        _backgroundJobClient = backgroundJobClient;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<GeneralResult<OrderStatusResponseDto>> UpdateStatusAsync(
        Guid orderId, UpdateOrderStatusDto dto, Guid tenantId, Guid userId, string tenantRole)
    {
        if (tenantRole?.Trim().ToLowerInvariant() == TenantRoles.Viewer.ToLowerInvariant())
            return GeneralResult<OrderStatusResponseDto>.Fail(
                new Error("Forbidden", "ForbiddenRole", "You do not have permission to change order status."));

        // Load with items so we can restore stock on cancellation
        var order = await _unitOfWork.Orders.GetByIdWithItemsAsync(orderId, tenantId);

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

        // Deduct Stock if transitioning from Received (Manual) to Confirmed
        var lowStockEvents = new List<(Guid variantId, string productName, string sizeLabel, int stockQuantity)>();
        Guid? ownerId = null;

        if (fromStatus == OrderStates.Received && toStatus == OrderStates.Confirmed)
        {
            var ownerQuery = _unitOfWork.TenantMemberships.GetQueryable()
                .Where(m => m.TenantId == tenantId && m.Role == "owner" && m.Status == "active")
                .Select(m => m.UserId)
                .Take(1);

            ownerId = ownerQuery.FirstOrDefault();

            foreach (var item in order.OrderItems)
            {
                ProductVariantSizeStock? sizeStock = null;

                if (item.ProductVariantSizeStockId.HasValue)
                {
                    sizeStock = await _unitOfWork.ProductVariantSizeStocks
                        .GetByIdAsync(tenantId, item.ProductVariantSizeStockId.Value);
                }
                else if (!string.IsNullOrWhiteSpace(item.SizeLabel))
                {
                    sizeStock = await _unitOfWork.ProductVariantSizeStocks
                        .GetByLabelsAsync(tenantId, item.ProductName, item.VariantLabel ?? "", item.SizeLabel);
                }

                if (sizeStock != null)
                {
                    var variant = await _unitOfWork.ProductVariants.GetByIdAsync(tenantId, sizeStock.ProductVariantId);

                    if (sizeStock.StockQuantity < item.Quantity)
                    {
                        return GeneralResult<OrderStatusResponseDto>.Fail(
                            Errors.Validation(
                                $"Cannot confirm order: Insufficient stock for {item.ProductName} - {sizeStock.SizeLabel}.",
                                "InsufficientStock"));
                    }

                    sizeStock.StockQuantity -= item.Quantity;

                    if (ownerId.HasValue && variant != null && sizeStock.StockQuantity <= variant.LowStockThreshold)
                    {
                        lowStockEvents.Add((sizeStock.ProductVariantId, item.ProductName, sizeStock.SizeLabel, sizeStock.StockQuantity));
                    }
                }
            }
        }

        // Restore stock if cancelling an order whose stock was already deducted
        if (toStatus == OrderStates.Cancelled && DeductedStates.Contains(fromStatus))
        {
            foreach (var item in order.OrderItems)
            {
                ProductVariantSizeStock? sizeStock = null;

                if (item.ProductVariantSizeStockId.HasValue)
                {
                    sizeStock = await _unitOfWork.ProductVariantSizeStocks
                        .GetByIdAsync(tenantId, item.ProductVariantSizeStockId.Value);
                }
                else if (!string.IsNullOrWhiteSpace(item.SizeLabel))
                {
                    sizeStock = await _unitOfWork.ProductVariantSizeStocks
                        .GetByLabelsAsync(tenantId, item.ProductName, item.VariantLabel ?? "", item.SizeLabel);
                }

                if (sizeStock != null)
                {
                    sizeStock.StockQuantity += item.Quantity;
                }
            }
        }

        // Update order status
        order.CurrentState = toStatus;
        order.UpdatedAt = now;

        // Insert history row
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

        // Single SaveChanges — order update, stock restoration, and history insert in one transaction
        await _unitOfWork.SaveChangesAsync();

        // ⭐ AI-SYS-07: enqueue background AI tasks after order Received → Confirmed, and only then —
        // enqueuing before SaveChangesAsync would risk scheduling work for a transition that never committed.
        if (fromStatus == OrderStates.Received && toStatus == OrderStates.Confirmed)
        {
            _backgroundJobClient.Enqueue<IAiInsightsJob>(job =>
            job.ProcessAsync(tenantId, order.CustomerId, order.ConversationId, CancellationToken.None));

            if (order.ConversationId.HasValue)
            {
                _backgroundJobClient.Enqueue<IAiMemoryJob>(job =>
                    job.ProcessAsync(tenantId, order.ConversationId.Value, CancellationToken.None));
            }
        }

        // Send notifications safely outside the database transaction
        if (ownerId.HasValue && lowStockEvents.Any())
        {
            var distinctLowStock = lowStockEvents
                .GroupBy(e => e.variantId)
                .Select(g => g.First())
                .ToList();

            foreach (var evt in distinctLowStock)
            {
                try
                {
                    var type = evt.stockQuantity == 0 ? "out_of_stock" : "low_stock";
                    var title = evt.stockQuantity == 0 ? "Out of Stock" : "Low Stock Alert";
                    var message = $"{evt.productName} ({evt.sizeLabel}) stock has reached {evt.stockQuantity}.";
                    await _notificationService.NotifyAsync(
                        tenantId, ownerId.Value, type, title, message, "ProductVariant", evt.variantId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to send low stock notification for variant {VariantId}", evt.variantId);
                }
            }
        }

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
        var orderExists = await _unitOfWork.Orders.ExistsAsync(orderId, tenantId);

        if (!orderExists)
            return GeneralResult<List<OrderStatusHistoryDto>>.Fail(
                Errors.NotFound("Order not found.", "OrderNotFound"));

        var history = await _unitOfWork.OrderStatusHistories.GetByOrderIdAsync(orderId, tenantId);

        var dtos = history.Select(h => new OrderStatusHistoryDto
        {
            Id = h.Id,
            FromStatus = h.FromStatus,
            ToStatus = h.ToStatus,
            ChangedBy = h.ChangedBy,
            ChangedByName = h.ChangedByUser != null ? h.ChangedByUser.Name : null,
            ChangedByAi = h.ChangedByAi,
            Note = h.Note,
            CreatedAt = h.CreatedAt
        }).ToList();

        return GeneralResult<List<OrderStatusHistoryDto>>.Ok(dtos);
    }
}
