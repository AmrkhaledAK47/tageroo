using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class Category
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        //public Guid? CreatedBy { get; set; }
        //public Guid? UpdatedBy { get; set; }

        // Navigation
        public Tenant Tenant { get; set; } = null!;
        public ICollection<Product> Products { get; } = new HashSet<Product>();
       
    }
}
