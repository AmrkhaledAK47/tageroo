using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TagerAI.BLL.Extensions;

namespace TagerAI.API.Hubs;

[Authorize]
public class InboxHub : Hub
{
    private readonly ILogger<InboxHub> _logger;

    public InboxHub(ILogger<InboxHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var tenantId = Context.User?.GetTenantId();

        if (!tenantId.HasValue)
        {
            _logger.LogWarning(
                "InboxHub connection rejected - missing tenantId claim. ConnectionId: {ConnectionId}",
                Context.ConnectionId);

            Context.Abort();
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, InboxHubGroups.ForTenant(tenantId.Value));

        _logger.LogInformation(
            "InboxHub client connected. ConnectionId: {ConnectionId}, TenantId: {TenantId}",
            Context.ConnectionId,
            tenantId.Value);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var tenantId = Context.User?.GetTenantId();

        if (tenantId.HasValue)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, InboxHubGroups.ForTenant(tenantId.Value));

            _logger.LogInformation(
                "InboxHub client disconnected. ConnectionId: {ConnectionId}, TenantId: {TenantId}",
                Context.ConnectionId,
                tenantId.Value);
        }

        if (exception is not null)
        {
            _logger.LogWarning(
                exception,
                "InboxHub disconnected with error. ConnectionId: {ConnectionId}",
                Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }
}
