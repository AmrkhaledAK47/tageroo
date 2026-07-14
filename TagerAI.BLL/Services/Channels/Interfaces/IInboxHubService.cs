using TagerAI.BLL.DTOs.Channels;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IInboxHubService
{
    Task SendReceiveMessageAsync(Guid tenantId, ReceiveMessageEventDto notification, CancellationToken cancellationToken = default);
    Task SendMessageStatusChangedAsync(Guid tenantId, MessageStatusChangedDto notification, CancellationToken cancellationToken = default);
    Task SendConversationReadAsync(Guid tenantId, ConversationReadDto notification, CancellationToken cancellationToken = default);
    Task SendChannelStatusChangedAsync(Guid tenantId, ChannelStatusChangedDto notification, CancellationToken cancellationToken = default);
}
