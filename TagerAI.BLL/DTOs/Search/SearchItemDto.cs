using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Search
{
    public class SearchItemDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public string? Badge { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
    }
}
