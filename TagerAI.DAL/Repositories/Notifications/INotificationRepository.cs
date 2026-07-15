namespace TagerAI.DAL.Repositories.Notifications;

public interface INotificationRepository
{
    Task CreateChannelDisconnectedForOwnersAsync(Guid tenantId, Guid channelId, string message, CancellationToken cancellationToken = default);
}
