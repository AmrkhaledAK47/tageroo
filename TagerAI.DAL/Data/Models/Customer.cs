using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class Customer
    {
        public Guid Id { get; set; }
        public string? InstagramId { get; set; }
        public string? DisplayName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public float AverageResponseMinutes { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public DateTime? CreatedAt { get; set; }

        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public ICollection<CustomerTag> Customers { get; } = new HashSet<CustomerTag>();
        public ICollection<Conversation> Conversations { get; } = new HashSet<Conversation>();
        public ICollection<Order> Orders { get; } = new HashSet<Order>();



    }
}
