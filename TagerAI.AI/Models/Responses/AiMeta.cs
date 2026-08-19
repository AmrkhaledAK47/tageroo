using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TagerAI.AI.Models.Responses;

public class AiMetaItem
{
    [JsonPropertyName("fieldConfidence")]
    public Dictionary<string, double> FieldConfidence { get; set; } = new();

    [JsonPropertyName("missingFields")]
    public List<string> MissingFields { get; set; } = new();
}

public class AiMeta
{
    [JsonPropertyName("overallConfidence")]
    public double OverallConfidence { get; set; }

    [JsonPropertyName("fieldConfidence")]
    public Dictionary<string, double> FieldConfidence { get; set; } = new();

    [JsonPropertyName("missingFields")]
    public List<string> MissingFields { get; set; } = new();

    [JsonPropertyName("items")]
    public List<AiMetaItem> Items { get; set; } = new();
}