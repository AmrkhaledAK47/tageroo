using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Orders;

public interface IOrderService
{
    Task<GeneralResult<List<OrderSummaryDto>>> GetOrdersAsync(Guid tenantId, string? status);
    Task<GeneralResult<OrderDetailsDto>> GetOrderDetailsAsync(Guid orderId, Guid tenantId);
    Task<GeneralResult<Guid>> CreateOrderAsync(CreateOrderDto dto, Guid tenantId, Guid userId);
    Task<GeneralResult<bool>> UpdateOrderAsync(Guid orderId, UpdateOrderDto dto, Guid tenantId, Guid userId);
    Task<GeneralResult<bool>> DeleteOrderAsync(Guid orderId, Guid tenantId);
}
