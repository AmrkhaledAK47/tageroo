using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Jobs
{
    public interface IHangfireHealthMonitorJob
    {
        Task CheckDeadLetterThresholdAsync(CancellationToken ct = default);
    }
}
