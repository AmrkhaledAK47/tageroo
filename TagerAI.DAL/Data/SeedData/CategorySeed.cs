using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class CategorySeed
{
    public static readonly Category[] Data =
    [
        Category("a-cat-dresses", "tenant-a", "Dresses"),
        Category("a-cat-abayas", "tenant-a", "Abayas"),
        Category("a-cat-accessories", "tenant-a", "Accessories"),
        Category("b-cat-hoodies", "tenant-b", "Hoodies"),
        Category("b-cat-tshirts", "tenant-b", "T-Shirts"),
        Category("b-cat-caps", "tenant-b", "Caps")
    ];

    private static Category Category(string id, string tenant, string name) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        Name = name,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt
    };
}
