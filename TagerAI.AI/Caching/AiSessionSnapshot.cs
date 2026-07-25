namespace TagerAI.AI.Caching;

public sealed record AiSessionSnapshot(
    Guid TenantId,
    Guid ConversationId,
    IReadOnlyList<AiSessionMessage> Messages,
    DateTimeOffset UpdatedAt);

public sealed record AiSessionMessage(string Role, string Content);
