using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        public string? VariantLabel { get; set; }
        public int UnitPrice { get; set; }
        public int Quantity { get; set; }

        public Guid OrderId { get; set; }
        public Order? Order { get; set; }
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public ICollection<Order> Orders { get; } = new HashSet<Order>();

    }
}
