using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Jobs.AiMemoryJob
{
    public interface IAiMemoryJob
    {
        Task ProcessAsync(Guid tenantId, Guid conversationId, CancellationToken ct = default);
    }
}
