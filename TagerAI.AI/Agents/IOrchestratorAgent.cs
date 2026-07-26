using Microsoft.Extensions.AI;
using TagerAI.AI.Models.Responses;

namespace TagerAI.AI.Agents;

public interface IOrchestratorAgent : IChatClient
{
    Task<IntentClassificationResult> ClassifyMessageAsync(IEnumerable<ChatMessage> chatMessages, CancellationToken ct = default);
    Task<IntentClassificationResult> ClassifyMessageAsync(string customerMessage, CancellationToken ct = default);
}
