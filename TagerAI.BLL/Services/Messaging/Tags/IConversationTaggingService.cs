namespace TagerAI.BLL.Services.Messaging.Tags;

public interface IConversationTaggingService
{
    Task ApplyTagAsync(Guid tenantId, Guid conversationId, string tagKey, string source, CancellationToken ct = default);
}
