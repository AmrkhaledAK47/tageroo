using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public class MessageRepository : IMessageRepository
{
    private readonly AppDbContext _context;

    public MessageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByChannelMessageIdAsync(Guid tenantId, Guid conversationId, string channelMessageId, CancellationToken cancellationToken = default)
    {
        return await _context.Messages
            .AnyAsync(message => message.TenantId == tenantId && message.ConversationId == conversationId && message.ChannelMessageId == channelMessageId, cancellationToken);
    }

    public async Task<Message> CreateAsync(Message message)
    {
        await _context.Messages.AddAsync(message);

        return message;
    }

    public async Task<List<Message>> GetByConversationAsync(Guid tenantId, Guid conversationId, int page, int pageSize)
    {
        var skip = Math.Max(page - 1, 0) * pageSize;

        return await _context.Messages
            .Where(message => message.TenantId == tenantId && message.ConversationId == conversationId)
            .Include(message => message.ProductAttachments)
            .Include(message => message.Dispatches)
            .OrderBy(message => message.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<(List<Message> Items, bool HasMore)> GetByConversationBeforeAsync(
        Guid tenantId,
        Guid conversationId,
        DateTimeOffset? beforeCreatedAt,
        Guid? beforeId,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Messages
            .AsNoTracking()
            .Where(message => message.TenantId == tenantId && message.ConversationId == conversationId)
            .Include(message => message.ProductAttachments)
            .Include(message => message.Dispatches)
            .AsSplitQuery();

        if (beforeCreatedAt.HasValue && beforeId.HasValue)
        {
            query = query.Where(message =>
                message.CreatedAt < beforeCreatedAt.Value ||
                (message.CreatedAt == beforeCreatedAt.Value && message.Id.CompareTo(beforeId.Value) < 0));
        }

        var newestFirst = await query
            .OrderByDescending(message => message.CreatedAt)
            .ThenByDescending(message => message.Id)
            .Take(pageSize + 1)
            .ToListAsync(cancellationToken);

        var hasMore = newestFirst.Count > pageSize;
        if (hasMore)
        {
            newestFirst.RemoveAt(newestFirst.Count - 1);
        }

        newestFirst.Reverse();
        return (newestFirst, hasMore);
    }

    public Task<Message?> GetByIdAsync(Guid tenantId, Guid messageId, CancellationToken cancellationToken = default)
    {
        return _context.Messages
            .Include(message => message.ProductAttachments)
            .Include(message => message.Dispatches)
            .AsSplitQuery()
            .FirstOrDefaultAsync(message => message.TenantId == tenantId && message.Id == messageId, cancellationToken);
    }

    public Task<Message?> GetByClientMessageIdAsync(Guid tenantId, Guid clientMessageId, CancellationToken cancellationToken = default)
    {
        return _context.Messages
            .AsNoTracking()
            .Include(message => message.ProductAttachments)
            .Include(message => message.Dispatches)
            .AsSplitQuery()
            .FirstOrDefaultAsync(message => message.TenantId == tenantId && message.ClientMessageId == clientMessageId, cancellationToken);
    }

    public Task<MessageDispatch?> GetDispatchByProviderMessageIdAsync(
        Guid tenantId,
        Guid channelId,
        string providerMessageId,
        CancellationToken cancellationToken = default)
    {
        return _context.MessageDispatches
            .Include(dispatch => dispatch.Message)
            .ThenInclude(message => message.Dispatches)
            .FirstOrDefaultAsync(dispatch =>
                dispatch.TenantId == tenantId &&
                dispatch.ProviderMessageId == providerMessageId &&
                dispatch.Message.Conversation.ChannelId == channelId,
                cancellationToken);
    }

    public Task<Message?> GetByChannelMessageIdAsync(
        Guid tenantId,
        Guid channelId,
        string channelMessageId,
        CancellationToken cancellationToken = default)
    {
        return _context.Messages.FirstOrDefaultAsync(
            message =>
                message.TenantId == tenantId &&
                message.Conversation.ChannelId == channelId &&
                message.ChannelMessageId == channelMessageId,
            cancellationToken);
    }

    public Task<List<Message>> GetAgentMessagesBeforeAsync(Guid tenantId, Guid conversationId, DateTimeOffset timestamp, CancellationToken cancellationToken = default)
    {
        return _context.Messages
            .Include(message => message.Dispatches)
            .Where(message =>
                message.TenantId == tenantId &&
                message.ConversationId == conversationId &&
                message.SenderType == Data.Models.Messaging.Enums.MessageSenderTypes.Agent &&
                message.CreatedAt <= timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateDeliveryStatusAsync(Guid tenantId, Guid messageId, string deliveryStatus)
    {
        var message = _context.Messages.Local
            .FirstOrDefault(current => current.TenantId == tenantId && current.Id == messageId)
            ?? await _context.Messages
                .FirstOrDefaultAsync(current => current.TenantId == tenantId && current.Id == messageId);

        if (message is null)
        {
            return;
        }

        message.DeliveryStatus = deliveryStatus;
    }
}
