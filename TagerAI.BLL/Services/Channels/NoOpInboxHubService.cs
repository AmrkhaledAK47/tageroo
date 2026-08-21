using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.BLL.Services.Channels;

/// <summary>
/// Temporary no-op stub for IInboxHubService.
/// Replaced by the real SignalR implementation in Prompt 5.
/// </summary>
internal sealed class NoOpInboxHubService : IInboxHubService
{
    public Task SendReceiveMessageAsync(Guid tenantId, ReceiveMessageEventDto notification, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task SendMessageStatusChangedAsync(Guid tenantId, MessageStatusChangedDto notification, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task SendConversationReadAsync(Guid tenantId, ConversationReadDto notification, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task SendChannelStatusChangedAsync(Guid tenantId, ChannelStatusChangedDto notification, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
