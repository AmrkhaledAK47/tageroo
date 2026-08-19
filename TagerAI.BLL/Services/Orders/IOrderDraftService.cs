using System;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Orders;

public interface IOrderDraftService
{
    Task<GeneralResult<OrderDraftResponseDto>> GetDraftAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);

    Task<GeneralResult<OrderDraftResponseDto>> SaveDraftAsync(Guid tenantId, Guid conversationId, Guid userId, SaveOrderDraftRequest request, CancellationToken cancellationToken = default);

    Task<GeneralResult<bool>> ClearDraftAsync(Guid tenantId, Guid conversationId, Guid userId, CancellationToken cancellationToken = default);

    Task<GeneralResult<OrderSummaryDto>> ConfirmDraftAsync(Guid tenantId, Guid conversationId, Guid userId, bool confirmedByAi = false, CancellationToken cancellationToken = default);
}

