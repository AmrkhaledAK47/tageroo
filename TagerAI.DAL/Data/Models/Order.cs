using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class Order:IAuditableEntity
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid CustomerId { get; set; }

        public Guid? ConversationId { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string CurrentState { get; set; } = "received";

        [Column(TypeName = "numeric(10,2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(50)]
        public string? Phone { get; set; }

        public string? ShippingAddress { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        public string? SpecialInstructions { get; set; }

        [Required]
        [MaxLength(50)]
        public string SourceType { get; set; } = "manual";

        public bool ConfirmedByAi { get; set; } = false;

        public Guid? AssignedTo { get; set; }

        public bool ConfirmationSent { get; set; } = false;

        public DateTimeOffset? ConfirmationSentAt { get; set; }

        public DateTimeOffset? ExportedAt { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }

        // Navigation
        public Tenant Tenant { get; set; } = null!;
        //todo: add customer and conversation navigation properties
        //public Customer Customer { get; set; } = null!;
        //public Conversation? Conversation { get; set; }
        public ApplicationUser? AssignedToUser { get; set; }
        public ApplicationUser? CreatedByUser { get; set; }
        public ApplicationUser? UpdatedByUser { get; set; }
        public ICollection<OrderItem> OrderItems { get; } = new HashSet<OrderItem>();
        public ICollection<OrderStatusHistory> StatusHistory { get; } = new HashSet<OrderStatusHistory>();
    }
}

