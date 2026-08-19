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

    public async Task<Conversation?> GetByIdAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .FirstOrDefaultAsync(conversation => conversation.TenantId == tenantId && conversation.Id == conversationId, cancellationToken);
    }

    public Task<Conversation?> GetDetailsAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        return _context.Conversations
            .AsNoTracking()
            .Include(conversation => conversation.Customer)
                .ThenInclude(customer => customer.Channels)
            .Include(conversation => conversation.Channel)
            .FirstOrDefaultAsync(conversation => conversation.TenantId == tenantId && conversation.Id == conversationId, cancellationToken);
    }

    public Task<Conversation?> GetByInstagramThreadIdAsync(
        Guid tenantId,
        Guid channelId,
        string instagramThreadId,
        CancellationToken cancellationToken = default)
    {
        return _context.Conversations
            .FirstOrDefaultAsync(conversation =>
                conversation.TenantId == tenantId &&
                conversation.ChannelId == channelId &&
                conversation.InstagramThreadId == instagramThreadId,
                cancellationToken);
    }

    public async Task<Conversation?> GetByCustomerAndChannelAsync(Guid tenantId, Guid customerId, Guid channelId)
    {
        return await _context.Conversations
            .Where(conversation => conversation.TenantId == tenantId &&
                                   conversation.CustomerId == customerId &&
                                   conversation.ChannelId == channelId)
            .FirstOrDefaultAsync();
    }

    public async Task<(List<Conversation> Items, int TotalCount)> GetInboxAsync(
        Guid tenantId,
        Guid? channelId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var skip = Math.Max(page - 1, 0) * pageSize;
        var query = _context.Conversations.AsNoTracking().Where(conversation => conversation.TenantId == tenantId);
        if (channelId.HasValue)
        {
            query = query.Where(conversation => conversation.ChannelId == channelId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Include(conversation => conversation.Channel)
            .Include(e => e.Customer)
                .ThenInclude(customer => customer.Channels)
            .OrderByDescending(conversation => conversation.LastMessageAt)
            .ThenByDescending(conversation => conversation.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(int TotalUnreadCount, int ChannelUnreadCount)> GetUnreadCountsAsync(
        Guid tenantId,
        Guid? channelId,
        CancellationToken cancellationToken = default)
    {
        var tenantConversations = _context.Conversations
            .Where(conversation => conversation.TenantId == tenantId);
        var totalUnreadCount = await tenantConversations
            .SumAsync(conversation => conversation.UnreadCount, cancellationToken);
        var channelUnreadCount = channelId.HasValue
            ? await tenantConversations
                .Where(conversation => conversation.ChannelId == channelId.Value)
                .SumAsync(conversation => conversation.UnreadCount, cancellationToken)
            : totalUnreadCount;

        return (totalUnreadCount, channelUnreadCount);
    }

    public async Task<bool> MarkReadAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var affected = await _context.Conversations
            .Where(conversation => conversation.TenantId == tenantId && conversation.Id == conversationId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(conversation => conversation.UnreadCount, 0)
                .SetProperty(conversation => conversation.UpdatedAt, DateTimeOffset.UtcNow), cancellationToken);

        return affected == 1;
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

    public async Task<int> IncrementUnreadCountAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var conversation = await FindTrackedOrStoredAsync(tenantId, conversationId);

        if (conversation is null)
        {
            return 0;
        }

        conversation.UnreadCount++;
        return conversation.UnreadCount;
    }

    public async Task UpdateLastMessageAsync(Guid tenantId, Guid conversationId, string preview, DateTime timestamp, CancellationToken cancellationToken = default)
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

    //-----------------------------------------------------------------------------------------

    public async Task<(List<Conversation> Items, int TotalCount)> GetInboxAsync(
    Guid tenantId, Guid? channelId, List<Guid>? tagIds, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var query = _context.Conversations
            .Where(c => c.TenantId == tenantId && c.DeletedAt == null)
            .AsQueryable();

        if (channelId.HasValue)
            query = query.Where(c => c.ChannelId == channelId.Value);

        if (tagIds is { Count: > 0 })
            query = query.Where(c => c.TagRelations.Any(r => tagIds.Contains(r.TagId)));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
        .Include(c => c.Customer)
            .ThenInclude(customer => customer.Channels)
        .Include(c => c.Channel)
        .Include(c => c.TagRelations)
            .ThenInclude(r => r.Tag)
        .OrderByDescending(c => c.TagRelations.Any(r => r.Tag.IsSystem))
        .ThenByDescending(c => c.LastMessageAt)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
    public async Task<List<Guid>> GetActiveConversationIdsSinceAsync(
    Guid tenantId, DateTimeOffset since, CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .Where(conversation => conversation.TenantId == tenantId
                && conversation.LastMessageAt != null
                && conversation.LastMessageAt >= since)
            .Select(conversation => conversation.Id)
            .ToListAsync(cancellationToken);
    }

    //-----------------------------------------------------------------------------------------

    public async Task<Conversation?> GetForSignalRPushAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .AsNoTracking()
            .Include(c => c.Customer)
            .Include(c => c.Channel)
            .Include(c => c.TagRelations)
                .ThenInclude(r => r.Tag)
            .FirstOrDefaultAsync(
                c => c.TenantId == tenantId && c.Id == conversationId,
                cancellationToken);
    }

}
