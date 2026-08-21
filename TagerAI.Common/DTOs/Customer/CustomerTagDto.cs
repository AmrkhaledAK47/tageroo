using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.Common.DTOs.Customer
{
    public class CustomerTagDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }

}
