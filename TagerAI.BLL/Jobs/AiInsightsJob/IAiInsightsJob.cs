using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Jobs.AiInsightsJob
{
    public interface IAiInsightsJob
    {
        Task ProcessAsync(Guid tenantId, Guid customerId, CancellationToken ct = default);
    }
}
