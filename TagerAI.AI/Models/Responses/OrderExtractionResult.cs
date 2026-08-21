using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TagerAI.AI.Models.Responses;

public class OrderExtractionResult
{
    [JsonPropertyName("items")]
    public List<ExtractedOrderItem> Items { get; set; } = new();

    [JsonPropertyName("customerPhone")]
    public string? CustomerPhone { get; set; }

    [JsonPropertyName("shippingAddress")]
    public string? ShippingAddress { get; set; }

    [JsonPropertyName("reply")]
    public OrderReply Reply { get; set; } = new();

    [JsonPropertyName("aiMeta")]
    public AiMeta AiMeta { get; set; } = new();
}
