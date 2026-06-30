using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.BLL.Services.Channels;

/// <summary>
/// Temporary no-op stub for IInboxHubService.
/// Replaced by the real SignalR implementation in Prompt 5.
/// </summary>
internal sealed class NoOpInboxHubService : IInboxHubService
{
    public Task SendNewMessageAsync(Guid tenantId, NewMessageNotification notification)
    {
        return Task.CompletedTask;
    }
}
