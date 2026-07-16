using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Orders;


namespace TagerAI.BLL.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public DashboardStatsDto Stats { get; set; } = new();
        public List<OrderSummaryDto> RecentOrders { get; set; } = new();
        public AlertSnapshotDto Alerts { get; set; } = new();
        public ChartDataDto Charts { get; set; } = new();
    }
}
