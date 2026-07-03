using Microsoft.AspNetCore.SignalR;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.Hubs;

public class InboxHubService : IInboxHubService
{
    private readonly IHubContext<InboxHub> _hubContext;
    private readonly ILogger<InboxHubService> _logger;

    public InboxHubService(IHubContext<InboxHub> hubContext, ILogger<InboxHubService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task SendNewMessageAsync(Guid tenantId, NewMessageNotification notification)
    {
        var groupName = InboxHubGroups.ForTenant(tenantId);

        await _hubContext.Clients
            .Group(groupName)
            .SendAsync("ReceiveMessage", notification);

        _logger.LogInformation(
            "SignalR push sent to group {GroupName}. ConversationId: {ConversationId}, MessageId: {MessageId}",
            groupName,
            notification.ConversationId,
            notification.MessageId);
    }
}
