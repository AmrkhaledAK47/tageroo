using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Jobs.AiMessageProcessingJob
{
    public interface IAiMessageProcessingJob
    {
        
        Task ProcessAsync(
            Guid tenantId,
            Guid conversationId,
            Guid messageId,
            CancellationToken ct = default);
    }

}
