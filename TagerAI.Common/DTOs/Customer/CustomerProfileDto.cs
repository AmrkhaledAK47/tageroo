using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.Common.DTOs.Customer
{
    public class CustomerProfileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Notes { get; set; }
        public int TotalOrders { get; set; }
        public decimal LifetimeValue { get; set; }
        public DateTimeOffset? LastActiveAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        // AI-03: lets the frontend show "AI-suggested" badges on Name/Phone/Address individually.
        // "manual" | "ai" | null (null = field was never set by anyone yet).
        public string? NameSource { get; set; }
        public string? PhoneSource { get; set; }
        public string? AddressSource { get; set; }
        public string? NotesSource { get; set; }
        public string? NotesEn { get; set; }
        public string? NotesAr { get; set; }
        // public List<string> Tags { get; set; } = new();

        public List<CustomerOrderSummaryDto> RecentOrders { get; set; } = new();
        public List<CustomerChannelDto> Channels { get; set; } = new();

        public List<CustomerAppliedTagDto> Tags { get; set; } = new();   
        public List<CustomerInsightDto> Insights { get; set; } = new();
    }
}
