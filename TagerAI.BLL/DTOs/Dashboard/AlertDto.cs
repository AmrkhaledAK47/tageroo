using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Dashboard
{
    public class AlertDto
    {
        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty; // high / medium / low
        public int Count { get; set; }
        public string? EntityId { get; set; }
    }
}
