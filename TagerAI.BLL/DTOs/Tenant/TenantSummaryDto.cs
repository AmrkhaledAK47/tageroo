using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Tenant
{
    public class TenantSummaryDto
    {
        public Guid Id { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // owner / Customer Service / viewer
        public DateTimeOffset CreatedAt { get; set; }
    }
}
