using TagerAI.BLL.DTOs.Channels;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IInboxHubService
{
    /// <summary>
    /// Pushes a new message event to all SignalR clients connected
    /// to the specified tenant's inbox group.
    /// </summary>
    Task SendNewMessageAsync(Guid tenantId, NewMessageNotification notification);
}
