using System.Text.Json.Serialization;
using TagerAI.AI.Models.Enums;

namespace TagerAI.AI.Models.Responses;

public class IntentClassificationResult
{
    [JsonPropertyName("intent")]
    public AiIntents Intent { get; set; }
}
