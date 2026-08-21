using System;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.AI.Models.Responses;

namespace TagerAI.AI.Services;

public interface IOrderDraftPersistenceService
{
    Task PersistOrderDraftAsync(
        Guid tenantId,
        Guid conversationId,
        OrderExtractionResult orderResult,
        CancellationToken ct);
}
