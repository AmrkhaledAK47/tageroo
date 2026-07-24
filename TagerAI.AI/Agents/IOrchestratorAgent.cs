using TagerAI.AI.Models.Responses;

namespace TagerAI.AI.Agents;

public interface IOrchestratorAgent
{
    Task<IntentClassificationResult> ClassifyMessageAsync(string customerMessage, CancellationToken ct = default);
}
