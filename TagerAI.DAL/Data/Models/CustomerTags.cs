using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models
{
    public class CustomerTag
    {
        public Guid Id { get; set; }

        public string? Tag { get; set; }
        public string? Source { get; set; }
        public DateTime? AppliedAt { get; set; }


            public Guid CustomerId { get; set; }
            public Customer? Customer { get; set; }
    }
}
