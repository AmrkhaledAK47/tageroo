using Microsoft.Extensions.AI;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.AI.Models.Responses;

namespace TagerAI.AI.Agents;

public interface IOrderAgent
{
    Task<OrderExtractionResult> ExtractOrderAsync(IEnumerable<ChatMessage> messageHistory, CancellationToken ct = default);
}
