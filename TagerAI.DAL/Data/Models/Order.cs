using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class Order
    {
        public Guid Id { get; set; }

        public string? Status { get; set; }
        public int TotalAmount { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? CreatedAt { get; set; }


        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public Guid ConversationId { get; set; }
        public Conversation? Conversation { get; set; }
    }
}
