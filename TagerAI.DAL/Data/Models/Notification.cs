using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class Notification
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid? UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Type { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Polymorphic deep-link target type.
        /// Values: "order", "conversation", "product_variant", "channel"
        /// </summary>
        [MaxLength(50)]
        public string? EntityType { get; set; }

        /// <summary>The ID of the entity referenced by EntityType.</summary>
        public Guid? EntityId { get; set; }

        public bool IsRead { get; set; } = false;

        /// <summary>Only CreatedAt — notifications are never edited.</summary>
        public DateTimeOffset CreatedAt { get; set; }

        // Navigation
        public Tenant Tenant { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}
