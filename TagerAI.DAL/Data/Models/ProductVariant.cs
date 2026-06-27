using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class ProductVariant:IAuditableEntity
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid ProductId { get; set; }

        [MaxLength(100)]
        public string? Sku { get; set; }

        [MaxLength(100)]
        public string? Color { get; set; }

        public string? Description { get; set; }

        [Column(TypeName = "numeric(10,2)")]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "active";

        public int LowStockThreshold { get; set; } = 5;

        /// <summary>
        /// JSONB array of image objects: [{"url":"...","is_primary":true,"sort_order":0}]
        /// </summary>
        [Required]
        [Column(TypeName = "jsonb")]
        public string Images { get; set; } = "[]";

        public DateTimeOffset? DeletedAt { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }

        // Navigation
        public Tenant Tenant { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public ApplicationUser? CreatedByUser { get; set; }
        public ApplicationUser? UpdatedByUser { get; set; }
        public ICollection<ProductVariantSizeStock> SizeStocks { get; } = new HashSet<ProductVariantSizeStock>();
    }
}

