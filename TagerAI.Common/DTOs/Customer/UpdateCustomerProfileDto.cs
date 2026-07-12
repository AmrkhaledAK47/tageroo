using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.Common.DTOs.Customer
{
    

    public class UpdateCustomerProfileDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? City { get; set; }
       
    }
}
