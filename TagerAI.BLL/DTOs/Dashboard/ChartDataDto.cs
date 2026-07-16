using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Dashboard
{
    public class ChartDataDto
    {
        public List<RevenueChartPointDto> RevenueLast7Days { get; set; } = new();
        public List<OrderStatusBreakdownDto> OrderStatusBreakdown { get; set; } = new();
        public List<TopProductDto> TopProducts { get; set; } = new();
    }
}
