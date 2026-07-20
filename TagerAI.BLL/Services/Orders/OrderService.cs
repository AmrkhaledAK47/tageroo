using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders.Enums;
using TagerAI.DAL.Repositories.CSVOrderRep;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Orders;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppDbContext _context;
    private readonly ICSVOrderRepo _CSVOrderRepo;

    public OrderService(IUnitOfWork unitOfWork, AppDbContext context, ICSVOrderRepo CSVOrderRepo)
    {
        _unitOfWork = unitOfWork;
        _context = context;
        _CSVOrderRepo = CSVOrderRepo;
    }

    public async Task<GeneralResult<PaginatedList<OrderSummaryDto>>> GetOrdersAsync(
        Guid tenantId, string? status, string? dateFilter, string? search, int pageNumber, int pageSize)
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
            .Select(o => new OrderSummaryDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CurrentState = o.CurrentState,
                CustomerName = o.Customer != null ? o.Customer.Name! : "Unknown",
                TotalAmount = o.TotalAmount,
                CreatedAt = o.CreatedAt
            })
            .ToListAsync();

        var paginatedList = new PaginatedList<OrderSummaryDto>(orders, totalCount, pageNumber, pageSize);
        return GeneralResult<PaginatedList<OrderSummaryDto>>.Ok(paginatedList);
    }

    public async Task<GeneralResult<OrderDetailsDto>> GetOrderDetailsAsync(Guid orderId, Guid tenantId)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .Include(o => o.StatusHistory)
                .ThenInclude(h => h.ChangedByUser)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId);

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
                Address = dto.ShippingAddress
            };
            await _unitOfWork.Customers.CreateAsync(customer);
        }

        decimal calculatedTotal = 0;
        var orderItems = new List<OrderItem>();

        foreach (var item in dto.Items)
        {
            var subTotal = item.UnitPrice * item.Quantity;
            calculatedTotal += subTotal;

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
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            });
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

        await _unitOfWork.Orders.AddAsync(order);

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
        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<Guid>.Ok(order.Id);
    }

    public async Task<GeneralResult<bool>> UpdateOrderAsync(Guid orderId, UpdateOrderDto dto, Guid tenantId, Guid userId)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId);

        if (order == null)
            return GeneralResult<bool>.Fail(Errors.NotFound("Order not found.", "OrderNotFound"));

        if (!string.IsNullOrWhiteSpace(dto.CustomerName) || !string.IsNullOrWhiteSpace(dto.CustomerPhone))
        {
            if (order.Customer != null)
            {
                if (!string.IsNullOrWhiteSpace(dto.CustomerName)) order.Customer.Name = dto.CustomerName;
                if (!string.IsNullOrWhiteSpace(dto.CustomerPhone)) order.Customer.Phone = dto.CustomerPhone;
                
                _context.Customers.Update(order.Customer);
            }
        }

        if (dto.ShippingAddress != null) order.ShippingAddress = dto.ShippingAddress;
        if (dto.City != null) order.City = dto.City;
        if (dto.SpecialInstructions != null) order.SpecialInstructions = dto.SpecialInstructions;

        if (dto.Items != null)
        {
            // Step 1: Remove old items while EF still tracks them
            _context.OrderItems.RemoveRange(order.OrderItems);
            await _context.SaveChangesAsync(); // Flush deletes FIRST before adding new items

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

            // Step 3: Add new items via context (NOT via order.OrderItems)
            await _context.OrderItems.AddRangeAsync(newItems);
            order.TotalAmount = calculatedTotal;
        }

        order.UpdatedAt = DateTimeOffset.UtcNow;
        order.UpdatedBy = userId;

        // Do NOT call _context.Orders.Update(order) — order was loaded by EF and is already
        // in the change tracker as Modified. Calling Update() forces Modified state on all
        // navigation properties including the children, causing ConcurrencyException.
        await _context.SaveChangesAsync();
        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<bool>> DeleteOrderAsync(Guid orderId, Guid tenantId)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId);
        if (order == null)
            return GeneralResult<bool>.Fail(Errors.NotFound("Order not found.", "OrderNotFound"));

        _unitOfWork.Orders.Delete(order);
        await _unitOfWork.SaveChangesAsync();
        return GeneralResult<bool>.Ok(true);
    }






    public async Task<GeneralResult<byte[]>> ExportOrdersAsync(
    Guid? tenantId, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, Guid? customerId)
    {
        var orders = await _CSVOrderRepo.GetOrdersForExportAsync(tenantId, status, dateFrom, dateTo, customerId);

        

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
