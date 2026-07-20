using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.Services.Notifications;
using TagerAI.BLL.Extensions;

namespace TagerAI.API.Controllers.Notification
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // GET /api/notifications
        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            var tenantId = User.GetTenantId();
            var userId = User.GetUserId();
            if (tenantId == null)
                return Unauthorized();

            // No generation here — SignalR pushes new ones in real time,
            // and the background sweep handles threshold-based checks.
            var result = await _notificationService.GetNotificationsAsync(tenantId.Value, userId);
            return Ok(result);
        }

        [HttpPatch("{id:guid}/read")]
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            var tenantId = User.GetTenantId();
            var userId = User.GetUserId();
            if (tenantId == null) return Unauthorized();

            var result = await _notificationService.MarkAsReadAsync(tenantId.Value, userId, id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPatch("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var tenantId = User.GetTenantId();
            var userId = User.GetUserId();
            if (tenantId == null) return Unauthorized();

            var result = await _notificationService.MarkAllAsReadAsync(tenantId.Value, userId);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Dismiss(Guid id)
        {
            var tenantId = User.GetTenantId();
            var userId = User.GetUserId();
            if (tenantId == null) return Unauthorized();

            var result = await _notificationService.DismissAsync(tenantId.Value, userId, id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }
    }
}
