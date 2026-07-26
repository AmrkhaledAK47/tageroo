using System;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.AI.Models.Responses;

namespace TagerAI.AI.Guardrails;

public interface IGuardrailService
{
    Task<GuardrailResult<OrderExtractionResult>> CheckOrderDraftAsync(
        Guid tenantId,
        Guid conversationId,
        OrderExtractionResult result,
        CancellationToken cancellationToken = default);

    Task<GuardrailResult<CustomerReplyResult>> CheckReplyAsync(
        Guid tenantId,
        Guid conversationId,
        CustomerReplyResult result,
        CancellationToken cancellationToken = default);
}
