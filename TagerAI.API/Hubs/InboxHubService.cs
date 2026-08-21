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

    public Task SendReceiveMessageAsync(Guid tenantId, ReceiveMessageEventDto notification, CancellationToken cancellationToken = default)
        => SendAsync(tenantId, "ReceiveMessage", notification, cancellationToken);

    public Task SendMessageStatusChangedAsync(Guid tenantId, MessageStatusChangedDto notification, CancellationToken cancellationToken = default)
        => SendAsync(tenantId, "MessageStatusChanged", notification, cancellationToken);

    public Task SendConversationReadAsync(Guid tenantId, ConversationReadDto notification, CancellationToken cancellationToken = default)
        => SendAsync(tenantId, "ConversationRead", notification, cancellationToken);

    public Task SendChannelStatusChangedAsync(Guid tenantId, ChannelStatusChangedDto notification, CancellationToken cancellationToken = default)
        => SendAsync(tenantId, "ChannelStatusChanged", notification, cancellationToken);

    private async Task SendAsync<T>(Guid tenantId, string eventName, T notification, CancellationToken cancellationToken)
    {
        var groupName = InboxHubGroups.ForTenant(tenantId);

        await _hubContext.Clients
            .Group(groupName)
            .SendAsync(eventName, notification, cancellationToken);

        // _logger.LogInformation(
        //     "SignalR event {EventName} sent to group {GroupName}",
        //     eventName,
        //     groupName);
    }
}
