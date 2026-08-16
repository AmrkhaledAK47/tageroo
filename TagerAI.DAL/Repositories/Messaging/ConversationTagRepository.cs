using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public class ConversationTagRepository : IConversationTagRepository
{
    private readonly AppDbContext _context;

    public ConversationTagRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ConversationTag> GetOrCreateTagAsync(Guid tenantId, string tagKey, string defaultColor, CancellationToken ct = default)
    {
        var tag = await _context.ConversationTags
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Name == tagKey, ct);

        if (tag != null)
        {
            return tag;
        }

        tag = new ConversationTag
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = tagKey,
            Color = defaultColor
        };

        _context.ConversationTags.Add(tag);
        return tag;
    }

    public async Task<ConversationTagRelation?> ApplyRelationIfNotExistsAsync(Guid tenantId, Guid conversationId, Guid tagId, string source, CancellationToken ct = default)
    {
        var exists = await _context.ConversationTagRelations
            .AnyAsync(r => r.ConversationId == conversationId && r.TagId == tagId, ct);

        if (!exists)
        {
            var relation = new ConversationTagRelation
            {
                TenantId = tenantId,
                ConversationId = conversationId,
                TagId = tagId,
                Source = source
            };

            _context.ConversationTagRelations.Add(relation);
            return relation;
        }

        return null;
    }

    public void DetachTag(ConversationTag tag)
    {
        _context.Entry(tag).State = EntityState.Detached;
    }

    public void DetachRelation(ConversationTagRelation relation)
    {
        _context.Entry(relation).State = EntityState.Detached;
    }
}
