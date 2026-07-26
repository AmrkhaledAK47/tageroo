using System.Text.Json.Serialization;

namespace TagerAI.AI.Models.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AiIntents
{
    Purchase,
    Inquiry,
    Complaint,
    Followup,
    Unclear
}
