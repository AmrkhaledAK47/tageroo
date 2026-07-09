using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class ConversationTagSeed
{
    public static readonly ConversationTag[] Data =
    [
        Tag("a-vtag-urgent", "tenant-a", "Urgent", "#DC2626", null),
        Tag("a-vtag-follow", "tenant-a", "Follow Up", "#2563EB", null),
        Tag("a-vtag-payment", "tenant-a", "Payment Pending", "#9333EA", null),
        Tag("b-vtag-urgent", "tenant-b", "Urgent", "#DC2626", null),
        Tag("b-vtag-follow", "tenant-b", "Follow Up", "#2563EB", null),
        Tag("b-vtag-payment", "tenant-b", "Payment Pending", "#9333EA", SeedIds.DeletedAt)
    ];

    private static ConversationTag Tag(string id, string tenant, string name, string color, DateTimeOffset? deletedAt) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        Name = name,
        Color = color,
        DeletedAt = deletedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt,
        CreatedBy = SeedIds.Id("platform-admin"),
        UpdatedBy = SeedIds.Id("platform-admin")
    };
}
