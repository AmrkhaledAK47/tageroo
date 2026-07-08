using TagerAI.BLL.DTOs.Channels;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IMessageService
{
    /// <summary>
    /// Checks deduplication via channel_message_id, then queues the message
    /// for persistence. Returns null if this message was already processed
    /// (duplicate webhook delivery). Returns the new Message entity otherwise.
    /// Caller owns SaveChangesAsync.
    /// </summary>
    Task<Message?> PersistAsync(
        Guid tenantId,
        Guid conversationId,
        IncomingMessageDto dto);
}
