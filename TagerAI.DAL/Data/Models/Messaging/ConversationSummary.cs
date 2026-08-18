using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models.Messaging
{
    public class ConversationSummary : ITenantScoped, IHasTimestamps
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid ConversationId { get; set; }
        public string Summary { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }

        public Conversation Conversation { get; set; } = null!;
        public Tenant Tenant { get; set; } = null!;
    }
}
