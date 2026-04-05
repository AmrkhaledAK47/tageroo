using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Sku { get; set; }

        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public ICollection<Order> Orders { get; } = new HashSet<Order>();
    }
}
