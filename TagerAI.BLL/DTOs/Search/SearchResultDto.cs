using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Search
{
    public class SearchResultDto
    {
        public List<SearchItemDto> Customers { get; set; } = new();
        public List<SearchItemDto> Orders { get; set; } = new();
        public List<SearchItemDto> Conversations { get; set; } = new();
        public List<SearchItemDto> Products { get; set; } = new();
        public int TotalCount { get; set; }
    }

}
