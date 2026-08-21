using Microsoft.Extensions.AI;
using TagerAI.AI.Models.Responses;

namespace TagerAI.AI.Agents;

public interface ICustomerReplyAgent : IChatClient
{
    Task<CustomerReplyResult> GenerateReplyAsync(IEnumerable<ChatMessage> messageHistory, CancellationToken ct = default);
}
