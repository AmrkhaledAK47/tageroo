using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Jobs.AIMemorySweepJob
{
    public interface IAiMemoryDailySweepJob
    {
        Task RunAsync(CancellationToken ct = default);
    }
}
