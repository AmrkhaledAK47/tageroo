using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Orders;

public interface IOrderService
{
    Task<GeneralResult<Guid>> CreateOrderAsync(CreateOrderDto dto, Guid tenantId, Guid userId);
}
