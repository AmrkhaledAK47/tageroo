using TagerAI.BLL.DTOs.Channels;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IOutboundMessageService
{
    /// <summary>
    /// Sends an outbound message from a merchant agent to a customer
    /// via the conversation's connected channel.
    ///
    /// Flow:
    /// 1. Load conversation.
    /// 2. Load channel via conversation.ChannelId.
    /// 3. Create Message entity with DeliveryStatus = "pending".
    /// 4. Send through the resolved channel provider.
    /// 5. Update message DeliveryStatus to "sent" or "failed".
    /// 6. Update conversation LastMessagePreview and LastMessageAt.
    /// 7. Commit all queued changes once.
    /// 8. Return SendMessageResponse.
    /// </summary>
    Task<SendMessageResponse> SendAsync(
        Guid tenantId,
        Guid conversationId,
        SendMessageRequest request,
        Guid? agentId,
        string senderType = TagerAI.DAL.Data.Models.Messaging.Enums.MessageSenderTypes.Agent,
        CancellationToken cancellationToken = default);

    Task<SendMessageResponse> SendAsync(
        Guid tenantId,
        Guid conversationId,
        string content,
        Guid? agentId,
        Guid clientMessageId,
        string senderType = TagerAI.DAL.Data.Models.Messaging.Enums.MessageSenderTypes.Agent,
        CancellationToken cancellationToken = default);

    Task<SendMessageResponse> RetryAsync(Guid tenantId, Guid messageId, Guid? agentId, CancellationToken cancellationToken = default);
}
