using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TagerAI.AI.Models.Responses;

public class OrderExtractionResult
{
    [JsonPropertyName("items")]
    public List<ExtractedOrderItem> Items { get; set; } = new();

    [JsonPropertyName("acknowledgment")]
    public string AcknowledgmentText { get; set; } = string.Empty;

    [JsonPropertyName("aiMeta")]
    public AiMeta AiMeta { get; set; } = new();
}
