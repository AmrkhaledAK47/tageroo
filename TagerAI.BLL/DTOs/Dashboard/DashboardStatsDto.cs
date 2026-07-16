using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Dashboard
{
    public class DashboardStatsDto
    {
        public int OrdersToday { get; set; }
        public int OrdersYesterday { get; set; }
        public decimal RevenueToday { get; set; }
        public decimal RevenueYesterday { get; set; }
        public int UnreadMessages { get; set; }
        public int MessagesNeedingFollowUp { get; set; }
        public int ActiveCustomers { get; set; }
        public int ReturningCustomers { get; set; }
    }
}
