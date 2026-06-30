using TagerAI.BLL.DTOs.Channels;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IWebhookOrchestrator
{
    /// <summary>
    /// Processes a single normalized incoming message end-to-end:
    /// resolve customer -> resolve conversation -> persist message ->
    /// commit transaction -> push SignalR notification.
    ///
    /// Throws ChannelNotFoundException if no Channel record exists in the
    /// DB for (tenantId, dto.ChannelType, dto.ExternalAccountId).
    ///
    /// Returns false if the message was a duplicate (already processed).
    /// Returns true on successful processing.
    /// </summary>
    Task<bool> HandleIncomingMessageAsync(
        Guid tenantId,
        IncomingMessageDto dto,
        CancellationToken cancellationToken = default);
}
