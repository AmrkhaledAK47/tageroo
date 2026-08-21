using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.Common.DTOs.Customer
{
    public class CustomerQueryDto
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public string? Tag { get; set; }
        public string SortBy { get; set; } = "last_active";
        public string SortDir { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
