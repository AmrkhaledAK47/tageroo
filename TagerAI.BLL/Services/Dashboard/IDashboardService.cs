using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Dashboard;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Dashboard
{
    public interface IDashboardService
    {
        Task<GeneralResult<DashboardSummaryDto>> GetSummaryAsync(Guid tenantId);
        Task<GeneralResult<AlertSnapshotDto>> GetAlertsAsync(Guid tenantId);
        Task<GeneralResult<ChartDataDto>> GetChartsAsync(Guid tenantId);
    }
}
