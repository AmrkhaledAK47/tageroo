using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class Product:IAuditableEntity
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid? CategoryId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Column(TypeName = "numeric(10,2)")]
        public decimal BasePrice { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "active";

        public DateTimeOffset? DeletedAt { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }

        // Navigation
        public Tenant Tenant { get; set; } = null!;
        public Category? Category { get; set; }
        public ApplicationUser? CreatedByUser { get; set; }
        public ApplicationUser? UpdatedByUser { get; set; }
        public ICollection<ProductVariant> Variants { get; } = new HashSet<ProductVariant>();
    }
}
