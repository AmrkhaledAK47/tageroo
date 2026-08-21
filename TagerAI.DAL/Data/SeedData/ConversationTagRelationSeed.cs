using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ConversationTagRelationSeed
{
    public static readonly ConversationTagRelation[] Data =
    [
        Relation("a-conv-1", "tenant-a", "a-vtag-payment", ConversationTagSources.Ai, 0.904m),
        Relation("a-conv-2", "tenant-a", "a-vtag-urgent", ConversationTagSources.Manual, null),
        Relation("b-conv-1", "tenant-b", "b-vtag-urgent", ConversationTagSources.Manual, null),
        Relation("b-conv-3", "tenant-b", "b-vtag-follow", ConversationTagSources.Ai, 0.777m)
    ];

    private static ConversationTagRelation Relation(string conversation, string tenant, string tag, string source, decimal? confidence) => new()
    {
        ConversationId = SeedIds.Id(conversation),
        TenantId = SeedIds.Id(tenant),
        TagId = SeedIds.Id(tag),
        Source = source,
        AiConfidence = confidence,
        AppliedAt = SeedIds.UpdatedAt
    };
}
