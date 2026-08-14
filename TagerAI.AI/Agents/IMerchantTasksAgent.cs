using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.AI.Models.Responses;

namespace TagerAI.AI.Agents
{
    public interface IMerchantTasksAgent
    {

        // conversationId is optional — some triggers (e.g. a manually-created order with no chat
        // history) won't have one, and the agent falls back to order-history-only analysis.
        Task<MerchantTasksResult> AnalyzeCustomerAsync(Guid customerId, Guid? conversationId = null, CancellationToken ct = default);
    }
}
