using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IConversationTagRepository
{
    Task<List<ConversationTag>> GetTagsForTenantAsync(Guid tenantId);

    Task<ConversationTag> CreateTagAsync(Guid tenantId, string name, string color, Guid createdBy);

    Task<GeneralResult<bool>> DeleteTagAsync(Guid tenantId, Guid tagId);

    Task AssignTagToConversationAsync(
        Guid tenantId, Guid conversationId, Guid tagId, string source, decimal? confidence, Guid assignedBy);

    Task RemoveTagFromConversationAsync(Guid tenantId, Guid conversationId, Guid tagId);

    Task<ConversationTag> GetOrCreateTagAsync(Guid tenantId, string tagKey, string defaultColor, CancellationToken ct = default);

    Task<ConversationTagRelation?> ApplyRelationIfNotExistsAsync(Guid tenantId, Guid conversationId, Guid tagId, string source, CancellationToken ct = default);

    void DetachTag(ConversationTag tag);

    void DetachRelation(ConversationTagRelation relation);
}
