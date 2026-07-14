namespace TagerAI.BLL.DTOs.Channels;

public sealed class ChannelWebhookEventDto
{
    public string EventType { get; init; } = null!;
    public IncomingMessageDto? IncomingMessage { get; init; }
    public MessageStatusUpdateDto? StatusUpdate { get; init; }
}
