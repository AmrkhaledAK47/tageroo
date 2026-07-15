using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.Common.DTOs.Customer
{
    public class CustomerOrderSummaryDto
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CurrentState { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public List<string> ItemsSummary { get; set; } = new();
    }
}
