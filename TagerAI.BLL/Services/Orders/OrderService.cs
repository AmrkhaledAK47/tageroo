using Azure.Storage.Blobs.Models;
using MailKit.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Text;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.BLL.Infrastructure.Email;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Services.Email;
using TagerAI.BLL.Services.Notifications;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.Models.Orders;
using TagerAI.DAL.Data.Models.Orders.Enums;
using TagerAI.DAL.Repositories.CSVOrderRep;
using TagerAI.DAL.Repositories.Messaging;
using TagerAI.DAL.Repositories.Orders;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Orders;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppDbContext _context;
    private readonly INotificationService _notificationService;
    private readonly ICSVOrderRepo _CSVOrderRepo;
    private readonly IEmailService _emailService;
    private readonly EmailSettings _settings;
    private readonly IConversationRepository _conversationRepository;
    private readonly IOutboundMessageService _IOutboundMessageService;
    private readonly IOrderRepository _OrderRepository;
    private readonly ICurrentTenantAccessor _CurrentTenantAccessor;

    public OrderService(IUnitOfWork unitOfWork, ICSVOrderRepo CSVOrderRepo, AppDbContext context, INotificationService notificationService, IEmailService emailService, IOptions<EmailSettings> options, IConversationRepository conversationRepository, IOutboundMessageService IOutboundMessageService, IOrderRepository OrderRepository, ICurrentTenantAccessor CurrentTenantAccessor)
    {
        _unitOfWork = unitOfWork;
        _CSVOrderRepo = CSVOrderRepo;
        _context = context;
        _notificationService = notificationService;
        _emailService = emailService;
        _settings = options.Value;
        _conversationRepository = conversationRepository;
        _IOutboundMessageService = IOutboundMessageService;
        _OrderRepository = OrderRepository;
        _CurrentTenantAccessor = CurrentTenantAccessor;
    }



    public async Task<GeneralResult<PaginatedList<OrderSummaryDto>>> GetOrdersAsync(
        Guid tenantId, string? status, string? dateFilter, string? search, int pageNumber, int pageSize)
    {
        var (orders, totalCount) = await _unitOfWork.Orders.GetPagedAsync(
            tenantId, status, dateFilter, search, pageNumber, pageSize);

        var dtos = orders.Select(o => new OrderSummaryDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            CurrentState = o.CurrentState,
            CustomerName = o.Customer != null ? o.Customer.Name! : "Unknown",
            TotalAmount = o.TotalAmount,
            CreatedAt = o.CreatedAt
        }).ToList();

        var paginatedList = new PaginatedList<OrderSummaryDto>(dtos, totalCount, pageNumber, pageSize);
        return GeneralResult<PaginatedList<OrderSummaryDto>>.Ok(paginatedList);
    }

    public async Task<GeneralResult<OrderDetailsDto>> GetOrderDetailsAsync(Guid orderId, Guid tenantId)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, tenantId);

        if (order == null)
            return GeneralResult<OrderDetailsDto>.Fail(Errors.NotFound("Order not found.", "OrderNotFound"));

        var dto = new OrderDetailsDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CurrentState = order.CurrentState,
            TotalAmount = order.TotalAmount,
            Phone = order.Phone,
            ShippingAddress = order.ShippingAddress,
            City = order.City,
            SpecialInstructions = order.SpecialInstructions,
            CreatedAt = order.CreatedAt,
            Customer = new CustomerDto
            {
                Id = order.Customer.Id,
                Name = order.Customer.Name!,
                Phone = order.Customer.Phone
            },
            Items = order.OrderItems.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductName = i.ProductName,
                VariantLabel = i.VariantLabel,
                SizeLabel = i.SizeLabel,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                Subtotal = i.Subtotal
            }).ToList(),
            StatusHistory = order.StatusHistory.OrderByDescending(h => h.CreatedAt).Select(h => new OrderStatusHistoryDto
            {
                Id = h.Id,
                FromStatus = h.FromStatus,
                ToStatus = h.ToStatus,
                ChangedBy = h.ChangedBy,
                ChangedByName = h.ChangedByUser != null ? h.ChangedByUser.Name : null,
                ChangedByAi = h.ChangedByAi,
                Note = h.Note,
                CreatedAt = h.CreatedAt
            }).ToList()
        };

        return GeneralResult<OrderDetailsDto>.Ok(dto);
    }

    public async Task<GeneralResult<Guid>> CreateOrderAsync(CreateOrderDto dto, Guid tenantId, Guid userId)
    {
        // 1. Get or create dummy customer
        var customer = await _unitOfWork.Customers.GetByPhoneAsync(tenantId, dto.CustomerPhone);
        if (customer == null)
        {
            customer = new Customer
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Name = dto.CustomerName,
                Phone = dto.CustomerPhone,
                City = dto.City,
                Address = dto.ShippingAddress,
                //Email = dto.Email
            };
            await _unitOfWork.Customers.CreateAsync(customer);
        }

        decimal calculatedTotal = 0;
        var orderItems = new List<OrderItem>();
        var errors = new List<Error>();

        foreach (var item in dto.Items)
        {
            var subTotal = item.UnitPrice * item.Quantity;
            calculatedTotal += subTotal;

            if (item.ProductVariantSizeStockId.HasValue)
            {
                var sizeStock = await _unitOfWork.ProductVariantSizeStocks
                    .GetByIdAsync(tenantId, item.ProductVariantSizeStockId.Value);

                if (sizeStock != null)
                {
                    if (sizeStock.StockQuantity < item.Quantity)
                    {
                        errors.Add(new Error("Validation", "InsufficientStock", $"Insufficient stock for {item.ProductName} - {sizeStock.SizeLabel}."));
                        continue;
                    }

                    // For manual creation natively (Received state), stock is mathematically validated here preventing impossibles,
                    // but actual decrements only occur upon explicitly bridging states to 'Confirmed' via OrderStatusService.
                }
            }

            orderItems.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                ProductName = item.ProductName,
                VariantLabel = item.VariantLabel,
                SizeLabel = item.SizeLabel,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                Subtotal = subTotal,
                ProductVariantSizeStockId = item.ProductVariantSizeStockId,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            });
        }

        if (errors.Any())
        {
            return GeneralResult<Guid>.Fail(errors);
        }
        var order = new Order
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            OrderNumber = $"ORD-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}",
            CurrentState = OrderStates.Received,
            TotalAmount = calculatedTotal,
            Phone = dto.CustomerPhone,
            ShippingAddress = dto.ShippingAddress,
            City = dto.City,
            SpecialInstructions = dto.SpecialInstructions,
            SourceType = OrderSourceTypes.Manual,
            ConfirmedByAi = false,
            ConfirmationSent = false,
            CreatedBy = userId,
            CustomerId = customer.Id,
            OrderItems = orderItems,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        var trackorder = new OrderTracking
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            //Order = order,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.Orders.AddAsync(trackorder);
        // send the email of the page of tracking the order
        //await _emailService.SendEmailForTrackingOrdernAsync(dto.Email, order.Id);

        var history = new OrderStatusHistory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            OrderId = order.Id,
            ChangedBy = userId,
            ToStatus = OrderStates.Received,
            Note = "Order created natively.",
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _unitOfWork.OrderStatusHistories.AddAsync(history);
        customer.TotalOrders += 1;

        await _unitOfWork.SaveChangesAsync();

        var ownerUserId = await _context.TenantMemberships
           .Where(m => m.TenantId == tenantId && m.Role == "owner" && m.Status == "active")
           .Select(m => m.UserId)
           .FirstOrDefaultAsync();

        if (ownerUserId != Guid.Empty)
        {
            await _notificationService.NotifyAsync(
                tenantId, ownerUserId, "new_order",
                "New order received 🛍️",
                $"Order #{order.OrderNumber} — EGP {order.TotalAmount:N0}",
                "order", order.Id);

            if (customer.TotalOrders == 1)
            {
                await _notificationService.NotifyAsync(
                    tenantId, ownerUserId, "first_order",
                    "New customer placed first order ⭐",
                    $"{customer.Name ?? "A new customer"} placed their first order — EGP {order.TotalAmount:N0}",
                    "customer", customer.Id);
            }
        }

        return GeneralResult<Guid>.Ok(order.Id);
    }

    public async Task<GeneralResult<bool>> UpdateOrderAsync(Guid orderId, UpdateOrderDto dto, Guid tenantId, Guid userId)
    {
        var order = await _unitOfWork.Orders.GetByIdWithItemsAsync(orderId, tenantId);

        if (order == null)
            return GeneralResult<bool>.Fail(Errors.NotFound("Order not found.", "OrderNotFound"));

        if (!string.IsNullOrWhiteSpace(dto.CustomerName) || !string.IsNullOrWhiteSpace(dto.CustomerPhone))
        {
            if (order.Customer != null)
            {
                if (!string.IsNullOrWhiteSpace(dto.CustomerName)) order.Customer.Name = dto.CustomerName;
                if (!string.IsNullOrWhiteSpace(dto.CustomerPhone)) order.Customer.Phone = dto.CustomerPhone;

                _unitOfWork.Orders.UpdateCustomer(order.Customer);
            }
        }

        if (dto.ShippingAddress != null) order.ShippingAddress = dto.ShippingAddress;
        if (dto.City != null) order.City = dto.City;
        if (dto.SpecialInstructions != null) order.SpecialInstructions = dto.SpecialInstructions;

        if (dto.Items != null)
        {
            // Step 1: Remove old items while EF still tracks them
            _unitOfWork.Orders.RemoveItems(order.OrderItems);
            await _unitOfWork.Orders.SaveChangesAsync(); // Flush deletes FIRST before adding new items

            // Step 2: Build new items
            var newItems = new List<OrderItem>();
            decimal calculatedTotal = 0;

            foreach (var item in dto.Items)
            {
                var subTotal = item.UnitPrice * item.Quantity;
                calculatedTotal += subTotal;

                newItems.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    OrderId = orderId,  // Explicitly set FK — do NOT assign order.OrderItems
                    ProductName = item.ProductName,
                    VariantLabel = item.VariantLabel,
                    SizeLabel = item.SizeLabel,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Subtotal = subTotal,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                });
            }

            // Step 3: Add new items via repository (NOT via order.OrderItems)
            await _unitOfWork.Orders.AddItemsAsync(newItems);
            order.TotalAmount = calculatedTotal;
        }

        order.UpdatedAt = DateTimeOffset.UtcNow;
        order.UpdatedBy = userId;

        // Do NOT call Update(order) — order was loaded by EF and is already
        // in the change tracker as Modified. Calling Update() forces Modified state on all
        // navigation properties including the children, causing ConcurrencyException.
        await _context.SaveChangesAsync();
        await _notificationService.NotifyAsync(
        tenantId,
        userId,
        "order_status_changed",
        "Order Updated",
        $"Order #{order.OrderNumber} is now {order.CurrentState}",
        "order",
        order.Id);
        return GeneralResult<bool>.Ok(true);
    }


    public async Task<bool> ConfirmOrderAsync(Guid orderId)
    {
        var tracking = await _unitOfWork.Orders.GetByOrderTrackIdAsync(orderId);
        if (tracking is null)
            return false;

        if (tracking.status != StatusOptions.OrderReceived)
            throw new InvalidOperationException(
                $"Cannot confirm order {orderId}: current status is {tracking.status}.");


        var trackingLink = $"{_settings.FrontendBaseUrl.TrimEnd('/')}/TrackOrder/{orderId}";

        var order = await _OrderRepository.GetByIdAsync(orderId, (Guid)_CurrentTenantAccessor.TenantId!);
        

        if (order!.ConversationId != null)
        {
            await _IOutboundMessageService.SendAsync(
                (Guid)_CurrentTenantAccessor.TenantId,
                (Guid)order.ConversationId,
                $"Track your order here: {trackingLink}",
                agentId:null,
                clientMessageId: Guid.NewGuid(),
                senderType: MessageSenderTypes.Agent);
        }
        else
        {
            Console.WriteLine("can not find the conversation of this customer");
        }



        return await _unitOfWork.Orders.UpdateOrderTrackingStatusAsync(
            orderId, StatusOptions.OrderConfirmed);
    }

    public async Task<bool> MarkAsDeliveredAsync(Guid orderId)
    {
        var tracking = await _unitOfWork.Orders.GetByOrderTrackIdAsync(orderId);
        if (tracking is null)
            return false;

        if (tracking.status != StatusOptions.OrderConfirmed)
            throw new InvalidOperationException(
                $"Cannot mark order {orderId} as delivered: current status is {tracking.status}.");

        return await _unitOfWork.Orders.UpdateOrderTrackingStatusAsync(
            orderId, StatusOptions.Delivered);
    }
    public async Task<GeneralResult<OrderDetailsDto2>> getorderByidAsync(Guid orderId)
    {
        var order = await _unitOfWork.Orders.GetByOrderIdAsync(orderId);


        if (order == null)
            return GeneralResult<OrderDetailsDto2>.Fail(Errors.NotFound("Order not found.", "OrderNotFound"));

        var dto = new OrderDetailsDto2
        {
            CreatedAt = order.CreatedAt,
            CurrentState = order.CurrentState,
            StatusHistory = order.StatusHistory.OrderByDescending(h => h.CreatedAt).Select(h => new OrderStatusHistoryDto
            {
                Id = h.Id,
                FromStatus = h.FromStatus,
                ToStatus = h.ToStatus,
                ChangedBy = h.ChangedBy,
                ChangedByName = h.ChangedByUser != null ? h.ChangedByUser.Name : null,
                ChangedByAi = h.ChangedByAi,
                Note = h.Note,
                CreatedAt = h.CreatedAt
            }).ToList()
        };

        return GeneralResult<OrderDetailsDto2>.Ok(dto);
    }    
    
    public async Task<GeneralResult<byte[]>> ExportOrdersAsync(
    Guid? tenantId, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, Guid? customerId)
    {
        var orders = await _CSVOrderRepo.GetOrdersForExportAsync(tenantId, status, dateFrom, dateTo, customerId);

        if (orders.Count == 0)
        {
            return new GeneralResult<byte[]>
            {
                Success = false
            };
        }

        var csvBytes = BuildCsv(orders);

        var now = DateTimeOffset.UtcNow;
        foreach (var o in orders) o.ExportedAt = now;
        await _unitOfWork.SaveChangesAsync();

        var result = new GeneralResult<byte[]>
        {
            Success = true,
            Data = csvBytes
        };
        return result;
    }
    private byte[] BuildCsv(List<Order> orders)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Order Number,Customer Name,Phone,Address,City,Quantities,Total,Status,Date");

        foreach (var o in orders)
        {
            var items = string.Join("; ", o.OrderItems.Select(i => i.ProductName));
            var quantities = string.Join("; ", o.OrderItems.Select(i => i.Quantity));

            sb.AppendLine(string.Join(",",
                Escape(o.OrderNumber),
                Escape(o.Customer.Name),
                EscapePhone(o.Phone),
                Escape(o.ShippingAddress),
                Escape(o.City),
                //Escape(items),
                Escape(quantities),
                o.TotalAmount,
                Escape(o.CurrentState),
                o.CreatedAt
            ));
        }

        var utf8Bom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        return utf8Bom.GetBytes(sb.ToString());
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "\"\"";
        if ("=+-@".Contains(value[0])) value = "'" + value;
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    private static string EscapePhone(string? phone)
    {
        if (string.IsNullOrEmpty(phone)) return "\"\"";
        return $"\"=\"\"{phone}\"\"\"";
    }

    
}
