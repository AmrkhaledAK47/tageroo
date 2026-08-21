using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TagerAI.BLL.Extensions;

namespace TagerAI.API.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var tenantId = Context.User.GetTenantId();
            var userId = Context.User.GetUserId();

            if (tenantId != null)
            {
                await Groups.AddToGroupAsync(
                    Context.ConnectionId,
                    GroupName(tenantId.Value, userId));
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var tenantId = Context.User.GetTenantId();
            var userId = Context.User.GetUserId();

            if (tenantId != null)
            {
                await Groups.RemoveFromGroupAsync(
                    Context.ConnectionId,
                    GroupName(tenantId.Value, userId));
            }

            await base.OnDisconnectedAsync(exception);
        }

        public static string GroupName(Guid tenantId, Guid userId) =>
            $"tenant:{tenantId}:user:{userId}";
    }
}
