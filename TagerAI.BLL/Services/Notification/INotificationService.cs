using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Notification;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Notifications
{
    public interface INotificationService
    {
        Task<GeneralResult<NotificationListDto>> GetNotificationsAsync(Guid tenantId, Guid userId);
        Task<GeneralResult<bool>> MarkAsReadAsync(Guid tenantId, Guid userId, Guid notificationId);
        Task<GeneralResult<bool>> MarkAllAsReadAsync(Guid tenantId, Guid userId);
        Task<GeneralResult<bool>> DismissAsync(Guid tenantId, Guid userId, Guid notificationId);

        // Central entry point: event-driven code calls this directly.
        Task NotifyAsync(Guid tenantId, Guid userId, string type, string title, string message,
            string? entityType = null, Guid? entityId = null);

        // Runs the time-threshold sweep (called by the background job).
        Task RunThresholdChecksAsync(Guid tenantId, Guid userId);
    }
}
