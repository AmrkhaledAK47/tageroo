using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Orders;

public interface IOrderStatusService
{
    Task<GeneralResult<OrderStatusResponseDto>> UpdateStatusAsync(
        Guid orderId, UpdateOrderStatusDto dto, Guid tenantId, Guid userId, string tenantRole);

    Task<GeneralResult<List<OrderStatusHistoryDto>>> GetStatusHistoryAsync(
        Guid orderId, Guid tenantId);
}
