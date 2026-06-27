using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class ProductVariantSizeStock
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid ProductVariantId { get; set; }

        [Required]
        [MaxLength(50)]
        public string SizeLabel { get; set; } = string.Empty;

        public int StockQuantity { get; set; } = 0;

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }

        // Navigation
        public Tenant Tenant { get; set; } = null!;
        public ProductVariant ProductVariant { get; set; } = null!;
        public ICollection<OrderItem> OrderItems { get; } = new HashSet<OrderItem>();
    }
}
