using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Dashboard
{
    public class OrderStatusBreakdownDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
