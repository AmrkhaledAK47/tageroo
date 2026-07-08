using TagerAI.BLL.DTOs.Channels;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IConversationService
{
    /// <summary>
    /// Resolves the conversation for an incoming message.
    /// Lookup strategy (in order):
    /// 1. By InstagramThreadId if dto.ThreadId is not null.
    /// 2. Fallback: by (CustomerId, ChannelId).
    /// If found: queues unread count increment and last message preview update.
    /// If not found: creates a new Conversation row (queued, not committed).
    /// Returns the resolved Conversation.
    /// </summary>
    Task<Conversation> ResolveAsync(
        Guid tenantId,
        Guid channelId,
        Customer customer,
        IncomingMessageDto dto);
}
