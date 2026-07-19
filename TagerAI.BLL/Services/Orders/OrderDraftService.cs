using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.BLL.Exceptions;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;
using TagerAI.DAL.Data.Models.Orders.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Orders;

public class OrderDraftService : IOrderDraftService
{
    private readonly AppDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public OrderDraftService(AppDbContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    public async Task<GeneralResult<OrderDraftResponseDto>> GetDraftAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var conversation = await _context.Conversations
            .Include(c => c.Customer)
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.TenantId == tenantId, cancellationToken);

        if (conversation == null)
            return GeneralResult<OrderDraftResponseDto>.Fail(new Error("NotFound", "ConversationNotFound", "Conversation not found."));

        var draft = await _context.OrderDrafts
            .FirstOrDefaultAsync(d => d.ConversationId == conversationId && d.TenantId == tenantId, cancellationToken);

        var response = new OrderDraftResponseDto
        {
            ConversationId = conversationId,
            CustomerId = conversation.CustomerId,
            CustomerName = conversation.CustomerName ?? conversation.Customer?.Name,
            CustomerAvatar = conversation.CustomerName?.FirstOrDefault().ToString(),
            CustomerPhone = conversation.Customer?.Phone,
            CustomerCity = conversation.Customer?.City,
            IsValid = true,
            CartTotal = 0,
            Lines = new List<OrderDraftItemResponseDto>()
        };

        if (draft == null || string.IsNullOrWhiteSpace(draft.Items) || draft.Items == "[]")
        {
            return GeneralResult<OrderDraftResponseDto>.Ok(response);
        }

        var savedItems = JsonSerializer.Deserialize<List<SaveOrderDraftItemDto>>(draft.Items) ?? new List<SaveOrderDraftItemDto>();

        var productIds = savedItems.Select(i => i.ProductId).Distinct().ToList();
        var variantIds = savedItems.Select(i => i.ProductVariantId).Distinct().ToList();
        var sizeIds = savedItems.Select(i => i.SizeStockId).Distinct().ToList();

        var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, cancellationToken);
        var variants = await _context.ProductVariants.Where(v => variantIds.Contains(v.Id)).ToDictionaryAsync(v => v.Id, cancellationToken);
        var sizes = await _context.ProductVariantSizeStocks.Where(s => sizeIds.Contains(s.Id)).ToDictionaryAsync(s => s.Id, cancellationToken);

        foreach (var item in savedItems)
        {
            var line = new OrderDraftItemResponseDto
            {
                ProductId = item.ProductId,
                ProductVariantId = item.ProductVariantId,
                SizeStockId = item.SizeStockId,
                Quantity = item.Quantity,
                IsValid = true
            };

            products.TryGetValue(item.ProductId, out var product);
            variants.TryGetValue(item.ProductVariantId, out var variant);
            sizes.TryGetValue(item.SizeStockId, out var size);

            if (product == null)
            {
                line.IsValid = false;
                line.ValidationReasons.Add("Product no longer exists.");
            }
            else
            {
                line.ProductName = product.Name;
                if (product.DeletedAt != null || product.Status != ProductStatuses.Active)
                {
                    line.IsValid = false;
                    line.ValidationReasons.Add("Product is inactive or deleted.");
                }
            }

            if (variant == null)
            {
                line.IsValid = false;
                line.ValidationReasons.Add("Variant no longer exists.");
            }
            else
            {
                line.VariantName = variant.Color ?? variant.Sku ?? "Default";
                line.UnitPrice = variant.Price;
                if (variant.DeletedAt != null || variant.Status != ProductStatuses.Active)
                {
                    line.IsValid = false;
                    line.ValidationReasons.Add("Variant is inactive or deleted.");
                }
            }

            if (size == null)
            {
                line.IsValid = false;
                line.ValidationReasons.Add("Size no longer exists.");
            }
            else
            {
                line.SizeName = size.SizeLabel;
                if (size.StockQuantity < item.Quantity)
                {
                    line.IsValid = false;
                    line.ValidationReasons.Add($"Insufficient stock (Only {size.StockQuantity} available).");
                }
            }

            line.LineTotal = line.UnitPrice * line.Quantity;
            response.CartTotal += line.LineTotal;
            if (!line.IsValid) response.IsValid = false;

            response.Lines.Add(line);
        }

        return GeneralResult<OrderDraftResponseDto>.Ok(response);
    }

    public async Task<GeneralResult<OrderDraftResponseDto>> SaveDraftAsync(Guid tenantId, Guid conversationId, Guid userId, SaveOrderDraftRequest request, CancellationToken cancellationToken = default)
    {
        var conversation = await _context.Conversations
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.TenantId == tenantId, cancellationToken);

        if (conversation == null)
            return GeneralResult<OrderDraftResponseDto>.Fail(new Error("NotFound", "ConversationNotFound", "Conversation not found."));

        var draft = await _context.OrderDrafts
            .FirstOrDefaultAsync(d => d.ConversationId == conversationId && d.TenantId == tenantId, cancellationToken);

        string itemsJson = JsonSerializer.Serialize(request.Items ?? Array.Empty<SaveOrderDraftItemDto>());

        if (draft == null)
        {
            draft = new OrderDraft
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                ConversationId = conversationId,
                CustomerId = conversation.CustomerId,
                Items = itemsJson,
                CreatedBy = userId,
                UpdatedBy = userId
            };
            await _context.OrderDrafts.AddAsync(draft, cancellationToken);
        }
        else
        {
            draft.Items = itemsJson;
            draft.UpdatedBy = userId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return await GetDraftAsync(tenantId, conversationId, cancellationToken);
    }

    public async Task<GeneralResult<bool>> ClearDraftAsync(Guid tenantId, Guid conversationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var draft = await _context.OrderDrafts
            .FirstOrDefaultAsync(d => d.ConversationId == conversationId && d.TenantId == tenantId, cancellationToken);

        if (draft != null)
        {
            draft.Items = "[]";
            draft.UpdatedBy = userId;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<OrderSummaryDto>> ConfirmDraftAsync(Guid tenantId, Guid conversationId, Guid userId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var conversation = await _context.Conversations
                .Include(c => c.Customer)
                .FirstOrDefaultAsync(c => c.Id == conversationId && c.TenantId == tenantId, cancellationToken);

            if (conversation == null)
                return GeneralResult<OrderSummaryDto>.Fail(new Error("NotFound", "ConversationNotFound", "Conversation not found."));

            var draft = await _context.OrderDrafts
                .FromSqlInterpolated($"SELECT * FROM order_drafts WHERE conversation_id = {conversationId} AND tenant_id = {tenantId} FOR UPDATE")
                .FirstOrDefaultAsync(cancellationToken);

            if (draft == null || string.IsNullOrWhiteSpace(draft.Items) || draft.Items == "[]")
                return GeneralResult<OrderSummaryDto>.Fail(new Error("Validation", "CartEmpty", "The order cart is empty."));

            var savedItems = JsonSerializer.Deserialize<List<SaveOrderDraftItemDto>>(draft.Items) ?? new List<SaveOrderDraftItemDto>();

            if (!savedItems.Any())
                return GeneralResult<OrderSummaryDto>.Fail(new Error("Validation", "CartEmpty", "The order cart is empty."));

            var productIds = savedItems.Select(i => i.ProductId).Distinct().ToList();
            var variantIds = savedItems.Select(i => i.ProductVariantId).Distinct().ToList();
            var sizeIds = savedItems.Select(i => i.SizeStockId).Distinct().ToList();

            var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, cancellationToken);
            var variants = await _context.ProductVariants.Where(v => variantIds.Contains(v.Id)).ToDictionaryAsync(v => v.Id, cancellationToken);
            var sizes = await _context.ProductVariantSizeStocks.Where(s => sizeIds.Contains(s.Id)).ToDictionaryAsync(s => s.Id, cancellationToken);

            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0;
            var errors = new List<Error>();

            var ownerQuery = _context.TenantMemberships
                .Where(m => m.TenantId == tenantId && m.Role == "owner" && m.Status == "active")
                .Select(m => m.UserId)
                .Take(1);
            Guid? ownerId = await ownerQuery.FirstOrDefaultAsync(cancellationToken);

            foreach (var item in savedItems)
            {
                products.TryGetValue(item.ProductId, out var product);
                variants.TryGetValue(item.ProductVariantId, out var variant);
                sizes.TryGetValue(item.SizeStockId, out var size);

                if (product == null || product.DeletedAt != null || product.Status != ProductStatuses.Active)
                {
                    errors.Add(new Error("Validation", "InvalidProduct", $"Product {item.ProductId} is invalid or inactive."));
                    continue;
                }

                if (variant == null || variant.DeletedAt != null || variant.Status != ProductStatuses.Active)
                {
                    errors.Add(new Error("Validation", "InvalidVariant", $"Variant {item.ProductVariantId} is invalid or inactive."));
                    continue;
                }

                if (size == null)
                {
                    errors.Add(new Error("Validation", "InvalidSize", $"Size {item.SizeStockId} no longer exists."));
                    continue;
                }

                if (size.StockQuantity < item.Quantity)
                {
                    errors.Add(new Error("Validation", "InsufficientStock", $"Insufficient stock for {product.Name} - {size.SizeLabel}."));
                    continue;
                }

                // Decrease stock safely
                size.StockQuantity -= item.Quantity;
                
                if (ownerId.HasValue && size.StockQuantity <= variant.LowStockThreshold)
                {
                    var notification = new Notification
                    {
                        Id = Guid.NewGuid(),
                        TenantId = tenantId,
                        UserId = ownerId.Value,
                        Type = "low_stock",
                        Title = size.StockQuantity == 0 ? "Out of Stock" : "Low Stock Alert",
                        Message = $"{product.Name} ({size.SizeLabel}) stock has reached {size.StockQuantity}.",
                        EntityType = "ProductVariant",
                        EntityId = variant.Id,
                        IsRead = false,
                        CreatedAt = DateTimeOffset.UtcNow
                    };
                    await _context.Notifications.AddAsync(notification, cancellationToken);
                }

                var lineTotal = variant.Price * item.Quantity;
                totalAmount += lineTotal;

                orderItems.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    ProductVariantSizeStockId = size.Id,
                    ProductName = product.Name,
                    VariantLabel = variant.Color ?? variant.Sku ?? "Default",
                    SizeLabel = size.SizeLabel,
                    UnitPrice = variant.Price,
                    Quantity = item.Quantity,
                    Subtotal = lineTotal,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                });
            }

            if (errors.Any())
            {
                await transaction.RollbackAsync(cancellationToken);
                return GeneralResult<OrderSummaryDto>.Fail(errors);
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                CustomerId = conversation.CustomerId,
                ConversationId = conversation.Id,
                OrderNumber = $"ORD-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}",
                CurrentState = OrderStates.Confirmed,
                TotalAmount = totalAmount,
                Phone = conversation.Customer?.Phone,
                ShippingAddress = conversation.Customer?.Address,
                City = conversation.Customer?.City,
                SourceType = OrderSourceTypes.Manual,
                ConfirmedByAi = false,
                ConfirmationSent = false,
                CreatedBy = userId,
                UpdatedBy = userId,
                OrderItems = orderItems,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await _unitOfWork.Orders.AddAsync(order);

            var history = new OrderStatusHistory
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                OrderId = order.Id,
                ChangedBy = userId,
                ToStatus = OrderStates.Confirmed,
                Note = "Order confirmed from conversation draft.",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _unitOfWork.OrderStatusHistories.AddAsync(history);

            // Clear draft items
            draft.Items = "[]";
            draft.UpdatedBy = userId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            var summary = new OrderSummaryDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CurrentState = order.CurrentState,
                CustomerName = conversation.Customer?.Name ?? "Unknown",
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt
            };

            return GeneralResult<OrderSummaryDto>.Ok(summary);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return GeneralResult<OrderSummaryDto>.Fail(new Error("Exception", "ServerError", "An unexpected error occurred: " + ex.Message));
        }
    }
}
