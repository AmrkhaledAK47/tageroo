using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid OrderId { get; set; }

        /// <summary>
        /// Nullable — stock tracking may be disabled, or the size stock row
        /// may have been removed after the order was placed.
        /// Snapshot columns below preserve the historical data regardless.
        /// </summary>
        public Guid? ProductVariantSizeStockId { get; set; }

        /// <summary>Frozen product name at order creation time.</summary>
        [Required]
        [MaxLength(255)]
        public string ProductName { get; set; } = string.Empty;

        /// <summary>Frozen variant label (e.g. "Red") at order creation time.</summary>
        [MaxLength(255)]
        public string? VariantLabel { get; set; }

        /// <summary>Frozen size label (e.g. "L") at order creation time.</summary>
        [MaxLength(50)]
        public string? SizeLabel { get; set; }

        /// <summary>Frozen unit price at order creation time.</summary>
        [Column(TypeName = "numeric(10,2)")]
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        /// <summary>Stored subtotal — UnitPrice x Quantity, computed once at creation.</summary>
        [Column(TypeName = "numeric(10,2)")]
        public decimal Subtotal { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }

        // Navigation
        public Tenant Tenant { get; set; } = null!;
        public Order Order { get; set; } = null!;
        public ProductVariantSizeStock? ProductVariantSizeStock { get; set; }
    }
}
