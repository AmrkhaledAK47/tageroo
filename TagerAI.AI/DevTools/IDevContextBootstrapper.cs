using System;
using System.Threading;
using System.Threading.Tasks;

namespace TagerAI.AI.DevTools;

public interface IDevContextBootstrapper
{
    /// <summary>
    /// Ensures that the required dummy Customer, Channel, and Conversation records
    /// exist in the database for Dev UI testing.
    /// </summary>
    Task EnsureContextExistsAsync(Guid tenantId, Guid conversationId, Guid customerId, CancellationToken ct = default);
}
