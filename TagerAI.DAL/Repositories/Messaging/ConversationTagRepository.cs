using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TagerAI.Common.GeneralResult;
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

    public async Task<List<ConversationTag>> GetTagsForTenantAsync(Guid tenantId)
    {
        return await _context.ConversationTags
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<ConversationTag> CreateTagAsync(Guid tenantId, string name, string color, Guid createdBy)
    {
        var tag = new ConversationTag
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            Color = color,
            IsSystem = false, // merchant-created tags are never system tags
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            CreatedBy = createdBy,
            UpdatedBy = createdBy
        };

        _context.ConversationTags.Add(tag);
        await _context.SaveChangesAsync();

        return tag;
    }

    public async Task<GeneralResult<bool>> DeleteTagAsync(Guid tenantId, Guid tagId)
    {
        var tag = await _context.ConversationTags
            .FirstOrDefaultAsync(t => t.Id == tagId && t.TenantId == tenantId);

        if (tag is null)
        {
            return GeneralResult<bool>.Fail(
                new Error("NotFound", "TagNotFound", "Tag not found."));
        }

        if (tag.IsSystem)
        {
            return GeneralResult<bool>.Fail(
                new Error("Validation", "SystemTagLocked", "System tags cannot be deleted."));
        }

        tag.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return GeneralResult<bool>.Ok(true);
    }

    public async Task AssignTagToConversationAsync(
        Guid tenantId, Guid conversationId, Guid tagId, string source, decimal? confidence, Guid assignedBy)
    {
        var exists = await _context.ConversationTagRelations
            .AnyAsync(r => r.TenantId == tenantId
                        && r.ConversationId == conversationId
                        && r.TagId == tagId);

        if (exists)
        {
            return; // idempotent no-op, matches "no duplicate PK error if already assigned"
        }

        var relation = new ConversationTagRelation
        {
            TenantId = tenantId,
            ConversationId = conversationId,
            TagId = tagId,
            Source = source,
            AiConfidence = confidence,
            AppliedAt = DateTimeOffset.UtcNow,
        };

        _context.ConversationTagRelations.Add(relation);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // race condition: another request inserted the same relation between
            // the exists-check and SaveChanges — safe to swallow, end state is correct
        }
    }

    public async Task RemoveTagFromConversationAsync(Guid tenantId, Guid conversationId, Guid tagId)
    {
        var relation = await _context.ConversationTagRelations
            .FirstOrDefaultAsync(r => r.TenantId == tenantId
                                    && r.ConversationId == conversationId
                                    && r.TagId == tagId);

        if (relation is null)
        {
            return; // already removed — treat as success, not an error
        }

        _context.ConversationTagRelations.Remove(relation);
        await _context.SaveChangesAsync();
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
            Color = defaultColor,
            IsSystem = true,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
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
                Source = source,
                AppliedAt = DateTimeOffset.UtcNow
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
