using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public class ConversationRepository : IConversationRepository
{
    private const int LastMessagePreviewMaxLength = 150;

    private readonly AppDbContext _context;

    public ConversationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation?> GetByIdAsync(Guid tenantId, Guid conversationId)
    {
        return await _context.Conversations
            .FirstOrDefaultAsync(conversation => conversation.TenantId == tenantId && conversation.Id == conversationId);
    }

    public async Task<Conversation?> GetByInstagramThreadIdAsync(Guid tenantId, string instagramThreadId)
    {
        return await _context.Conversations
            .FirstOrDefaultAsync(conversation =>
                conversation.TenantId == tenantId &&
                conversation.InstagramThreadId == instagramThreadId);
    }

    public async Task<Conversation?> GetByCustomerAndChannelAsync(Guid tenantId, Guid customerId, Guid channelId)
    {
        return await _context.Conversations
            .Where(conversation => conversation.TenantId == tenantId &&
                                   conversation.CustomerId == customerId &&
                                   conversation.ChannelId == channelId)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Conversation>> GetInboxAsync(Guid tenantId, int page, int pageSize)
    {
        var skip = Math.Max(page - 1, 0) * pageSize;

        return await _context.Conversations
            .Where(conversation => conversation.TenantId == tenantId)
            .OrderByDescending(conversation => conversation.LastMessageAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Conversation> CreateAsync(Conversation conversation)
    {
        await _context.Conversations.AddAsync(conversation);

        return conversation;
    }

    public Task UpdateAsync(Conversation conversation)
    {
        _context.Conversations.Update(conversation);

        return Task.CompletedTask;
    }

    public async Task IncrementUnreadCountAsync(Guid tenantId, Guid conversationId)
    {
        var conversation = await FindTrackedOrStoredAsync(tenantId, conversationId);

        if (conversation is null)
        {
            return;
        }

        conversation.UnreadCount++;
    }

    public async Task UpdateLastMessageAsync(Guid tenantId, Guid conversationId, string preview, DateTime timestamp)
    {
        var conversation = await FindTrackedOrStoredAsync(tenantId, conversationId);

        if (conversation is null)
        {
            return;
        }

        conversation.LastMessagePreview = TruncatePreview(preview);
        conversation.LastMessageAt = ToUtcDateTimeOffset(timestamp);
    }

    private async Task<Conversation?> FindTrackedOrStoredAsync(Guid tenantId, Guid conversationId)
    {
        var trackedConversation = _context.Conversations.Local
            .FirstOrDefault(conversation => conversation.TenantId == tenantId && conversation.Id == conversationId);

        return trackedConversation ?? await GetByIdAsync(tenantId, conversationId);
    }

    private static string TruncatePreview(string preview)
    {
        return preview.Length <= LastMessagePreviewMaxLength
            ? preview
            : preview[..LastMessagePreviewMaxLength];
    }

    private static DateTimeOffset ToUtcDateTimeOffset(DateTime timestamp)
    {
        var utcTimestamp = timestamp.Kind == DateTimeKind.Utc
            ? timestamp
            : timestamp.ToUniversalTime();

        return new DateTimeOffset(utcTimestamp);
    }

    
}
