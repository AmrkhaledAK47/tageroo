using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IConversationTagRepository
{
    Task<ConversationTag> GetOrCreateTagAsync(Guid tenantId, string tagKey, string defaultColor, CancellationToken ct = default);
    Task<ConversationTagRelation?> ApplyRelationIfNotExistsAsync(Guid tenantId, Guid conversationId, Guid tagId, string source, CancellationToken ct = default);
    void DetachTag(ConversationTag tag);
    void DetachRelation(ConversationTagRelation relation);
}
