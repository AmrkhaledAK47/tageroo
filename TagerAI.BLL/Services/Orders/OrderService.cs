using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Orders;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GeneralResult<Guid>> CreateOrderAsync(CreateOrderDto dto, Guid tenantId, Guid userId)
    {
        // 1. Get or create dummy customer for this tester
        var customer = await _unitOfWork.Customers.GetByPhoneAsync(tenantId, dto.CustomerPhone);

        if (customer == null)
        {
            customer = new Customer
            {
                TenantId = tenantId,
                Name = dto.CustomerName,
                Phone = dto.CustomerPhone,
                City = dto.City,
                Address = dto.ShippingAddress
            };
            await _unitOfWork.Customers.CreateAsync(customer);
        }

        // 2. Create the order
        var order = new Order
        {
            TenantId = tenantId,
            OrderNumber = $"ORD-TEST-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}",
            CurrentState = OrderStates.Received,
            TotalAmount = dto.TotalAmount,
            Phone = dto.CustomerPhone,
            ShippingAddress = dto.ShippingAddress,
            City = dto.City,
            SpecialInstructions = dto.SpecialInstructions,
            SourceType = OrderSourceTypes.Manual,
            ConfirmedByAi = false,
            ConfirmationSent = false,
            CreatedBy = userId,
            Customer = customer
        };

        await _unitOfWork.Orders.AddAsync(order);

        // 3. Create initial status history (Received)
        var history = new OrderStatusHistory
        {
            TenantId = tenantId,
            Order = order,
            ChangedBy = userId,
            FromStatus = null,
            ToStatus = OrderStates.Received,
            Note = "Order created via API testing endpoint.",
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _unitOfWork.OrderStatusHistories.AddAsync(history);

        // 4. Save changes atomically
        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<Guid>.Ok(order.Id);
    }
}
