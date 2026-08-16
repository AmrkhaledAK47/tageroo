using System;

namespace TagerAI.Common.DTOs.Customer
{
    public class CustomerInsightDto
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public decimal? Confidence { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}