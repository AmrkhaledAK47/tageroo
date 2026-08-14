using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models.CRM
{
    public class CustomerInsight : ITenantScoped, IHasTimestamps
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid CustomerId { get; set; }
        public string InsightKey { get; set; } = null!;   // e.g. "preferred_size"
        public string InsightValue { get; set; } = null!;  // e.g. "M"
        public decimal? Confidence { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }

        public Customer Customer { get; set; } = null!;
        public Tenant Tenant { get; set; } = null!;
    }
}
