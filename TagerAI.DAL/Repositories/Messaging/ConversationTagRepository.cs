using global::TagerAI.Common.GeneralResult;
using global::TagerAI.DAL.Data.Context;
using global::TagerAI.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.DAL.Repositories.Messaging
{

    public class ConversationTagRepository : IConversationTagRepository
    {
        private readonly AppDbContext _context;
        private readonly IUnitOfWork _unitofwork;

        public ConversationTagRepository(AppDbContext context, IUnitOfWork unitofwork)
        {
            _context = context;
            _unitofwork = unitofwork;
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
            await _unitofwork.SaveChangesAsync();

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
            await _unitofwork.SaveChangesAsync();


            return GeneralResult<bool>.Ok(true);
        }

        public async Task AssignTagToConversationAsync(
            Guid tenantId, Guid conversationId, Guid tagId, string source, decimal? confidence, Guid? assignedBy)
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
                await _unitofwork.SaveChangesAsync();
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
            await _unitofwork.SaveChangesAsync();
        }
    }
}
