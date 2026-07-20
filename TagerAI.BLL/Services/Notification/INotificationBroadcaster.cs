using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Notification;

namespace TagerAI.BLL.Services.Notifications
{
    public interface INotificationBroadcaster
    {
        Task BroadcastAsync(Guid tenantId, Guid userId, NotificationRealtimeDto notification);
    }
}
