using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.Common.DTOs.Customer
{
    public class CustomerAppliedTagDto
    {
        public Guid TagId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Color { get; set; }
        // "manual" | "ai" — the frontend uses this to render an "AI" badge next to AI-applied tags.
        public string Source { get; set; } = string.Empty;
        public decimal? AiConfidence { get; set; }
    }
}
