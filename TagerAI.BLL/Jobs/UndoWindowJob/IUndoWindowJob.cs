using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Jobs.UndoWindowJob
{
    // Scaffolded per AI-SYS-07 AC for US-6 (stretch). Not wired to any trigger yet —
    // no code currently calls BackgroundJobClient.Schedule(...) for this job.
    public interface IUndoWindowJob
    {
        Task FinalizeIfNotUndoneAsync(Guid tenantId, Guid orderId, CancellationToken ct = default);
    }
}
