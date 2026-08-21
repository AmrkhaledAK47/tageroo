using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.Common.DTOs.Customer
{
    public class UpdateCustomerTagsDto
    {
        public List<Guid> TagIds { get; set; } = new();
    }
}
