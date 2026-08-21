using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models.Orders;
using TagerAI.DAL.Data.Models.Orders.Enums;

namespace TagerAI.BLL.Services.Orders;

public interface IOrderService
{
    Task<GeneralResult<PaginatedList<OrderSummaryDto>>> GetOrdersAsync(Guid tenantId, string? status, string? dateFilter, string? search, int pageNumber, int pageSize);
    Task<GeneralResult<OrderDetailsDto>> GetOrderDetailsAsync(Guid orderId, Guid tenantId);
    Task<GeneralResult<Guid>> CreateOrderAsync(CreateOrderDto dto, Guid tenantId, Guid userId);
    Task<GeneralResult<bool>> UpdateOrderAsync(Guid orderId, UpdateOrderDto dto, Guid tenantId, Guid userId);
    Task<bool> ConfirmOrderAsync(Guid orderId);
    Task<bool> MarkAsDeliveredAsync(Guid orderId);
    Task<GeneralResult<OrderDetailsDto2>> getorderByidAsync(Guid orderId);

    Task<GeneralResult<byte[]>> ExportOrdersAsync(
    Guid? tenantId, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, Guid? customerId);

}
