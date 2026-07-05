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

    public async Task<bool> ExistsByChannelMessageIdAsync(Guid tenantId, string channelMessageId)
    {
        return await _context.Messages
            .AnyAsync(message => message.TenantId == tenantId && message.ChannelMessageId == channelMessageId);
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
            .OrderBy(message => message.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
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
