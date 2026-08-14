using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.AI.Models.Responses;

namespace TagerAI.AI.Agents
{
    public interface IMerchantTasksAgent
    {
        Task<MerchantTasksResult> AnalyzeCustomerAsync(Guid customerId, CancellationToken ct = default);
    }
}
