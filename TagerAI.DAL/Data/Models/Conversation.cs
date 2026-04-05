using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class Conversation
    {
        public Guid Id { get; set; }
        public string? Sentiment { get; set; }
        public float SentimentScore { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public DateTime? CreatedAt { get; set; }



        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }


        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public ICollection<Order> Orders { get; } = new HashSet<Order>();

    }
}
