using Microsoft.AspNetCore.SignalR;
using TagerAI.BLL.DTOs.Notification;
using TagerAI.BLL.Services.Notifications;

namespace TagerAI.API.Hubs
{
    public class NotificationBroadcaster : INotificationBroadcaster
    {
        private readonly IHubContext<NotificationHub> _hub;
        private readonly ILogger<INotificationBroadcaster> _logger;

        public NotificationBroadcaster(IHubContext<NotificationHub> hub, ILogger<INotificationBroadcaster> logger)
        {
            _hub = hub;
            _logger = logger;
        }

        public async Task BroadcastAsync(Guid tenantId, Guid userId, NotificationRealtimeDto notification)
        {
            await _hub.Clients
                .Group(NotificationHub.GroupName(tenantId, userId))
                .SendAsync("NewNotification", notification);
            _logger.LogInformation("Broadcasted notification to tenant, {NotificationHub.GroupName}, user {UserId}: {Notification}", NotificationHub.GroupName(tenantId, userId), userId, notification);

        }
    }
}
