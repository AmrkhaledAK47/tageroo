using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class OrderStatusHistory
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid OrderId { get; set; }

        /// <summary>
        /// NULL on the first entry — represents the initial state transition
        /// from nothing into "received".
        /// </summary>
        [MaxLength(50)]
        public string? FromStatus { get; set; }

        [Required]
        [MaxLength(50)]
        public string ToStatus { get; set; } = string.Empty;

        /// <summary>NULL when changed by system or AI.</summary>
        public Guid? ChangedBy { get; set; }

        public bool ChangedByAi { get; set; } = false;

        public string? Note { get; set; }

        /// <summary>Only CreatedAt — this table is never updated.</summary>
        public DateTimeOffset CreatedAt { get; set; }

        // Navigation
        public Tenant Tenant { get; set; } = null!;
        public Order Order { get; set; } = null!;
        public ApplicationUser? ChangedByUser { get; set; }
    }
}
