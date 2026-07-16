using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.IntegrationTests;

internal sealed class TestInboxHubService : IInboxHubService
{
    public List<ReceiveMessageEventDto> ReceivedMessages { get; } = [];
    public List<MessageStatusChangedDto> StatusChanges { get; } = [];
    public List<ConversationReadDto> ReadEvents { get; } = [];

    public Task SendReceiveMessageAsync(
        Guid tenantId,
        ReceiveMessageEventDto notification,
        CancellationToken cancellationToken = default)
    {
        ReceivedMessages.Add(notification);
        return Task.CompletedTask;
    }

    public Task SendMessageStatusChangedAsync(
        Guid tenantId,
        MessageStatusChangedDto notification,
        CancellationToken cancellationToken = default)
    {
        StatusChanges.Add(notification);
        return Task.CompletedTask;
    }

    public Task SendConversationReadAsync(
        Guid tenantId,
        ConversationReadDto notification,
        CancellationToken cancellationToken = default)
    {
        ReadEvents.Add(notification);
        return Task.CompletedTask;
    }

    public Task SendChannelStatusChangedAsync(
        Guid tenantId,
        ChannelStatusChangedDto notification,
        CancellationToken cancellationToken = default) => Task.CompletedTask;
}
