using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Dashboard
{
    public class AlertSnapshotDto
    {
        public List<AlertDto> Alerts { get; set; } = new();
        public DateTimeOffset GeneratedAt { get; set; }
        public int TotalCount { get; set; }
        public int HighCount { get; set; }
        public int MediumCount { get; set; }
    }
}
