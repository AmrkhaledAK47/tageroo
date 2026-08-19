using System;
using System.Text.Json.Serialization;

namespace TagerAI.AI.Models.Responses;

public class CustomerReplyResult
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("claimedProductId")]
    public Guid? ClaimedProductId { get; set; }

    [JsonPropertyName("claimedProductVariantId")]
    public Guid? ClaimedProductVariantId { get; set; }

    [JsonPropertyName("claimedPrice")]
    public decimal? ClaimedPrice { get; set; }

    [JsonPropertyName("claimedInStock")]
    public bool? ClaimedInStock { get; set; }

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; } = 1.0;
}
