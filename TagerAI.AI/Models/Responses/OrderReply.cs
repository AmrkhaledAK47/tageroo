using System.Text.Json.Serialization;

namespace TagerAI.AI.Models.Responses;

public class OrderReply
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("requiresCustomerResponse")]
    public bool RequiresCustomerResponse { get; set; }

    [JsonPropertyName("nextExpectedField")]
    public string? NextExpectedField { get; set; }

    [JsonPropertyName("isOrderComplete")]
    public bool IsOrderComplete { get; set; }

    [JsonPropertyName("requiresReclassification")]
    public bool RequiresReclassification { get; set; }

    [JsonPropertyName("reclassificationReason")]
    public string? ReclassificationReason { get; set; }
}
