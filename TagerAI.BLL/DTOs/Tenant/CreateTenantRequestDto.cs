using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Tenant
{
    public class CreateTenantRequestDto
    {
        public string StoreName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public required string Slug { get; set; }
    }
}
