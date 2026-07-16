using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Dashboard
{
    public class TopProductDto
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
