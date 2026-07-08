using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class CustomerTagSeed
{
    public static readonly CustomerTag[] Data =
    [
        Tag("a-ctag-vip", "tenant-a", "VIP", "#E11D48", null),
        Tag("a-ctag-price", "tenant-a", "Price Sensitive", "#F59E0B", null),
        Tag("a-ctag-repeat", "tenant-a", "Repeat Customer", "#10B981", null),
        Tag("a-ctag-deleted", "tenant-a", "Old Segment", "#6B7280", SeedIds.DeletedAt),
        Tag("b-ctag-vip", "tenant-b", "VIP", "#6366F1", null),
        Tag("b-ctag-price", "tenant-b", "Price Sensitive", "#F97316", null),
        Tag("b-ctag-repeat", "tenant-b", "Repeat Customer", "#22C55E", null)
    ];

    private static CustomerTag Tag(string id, string tenant, string name, string color, DateTimeOffset? deletedAt) => new()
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
