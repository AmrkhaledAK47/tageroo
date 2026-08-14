using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.AI.Models.Responses
{
    public class MerchantTasksResult
    {
        public List<MerchantTaskTag> Tags { get; set; } = new();
        public List<MerchantTaskInsight> Insights { get; set; } = new();
    }

    public class MerchantTaskTag
    {
        public string Name { get; set; } = null!;
        public decimal? Confidence { get; set; }
    }

    public class MerchantTaskInsight
    {
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
        public decimal? Confidence { get; set; }
    }
}
