using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ProductSeed
{
    public static readonly Product[] Data =
    [
        Product("a-prod-black-dress", "tenant-a", "a-cat-dresses", "Black Satin Dress", "Elegant evening dress.", 1450, ProductStatuses.Active, null),
        Product("a-prod-abaya", "tenant-a", "a-cat-abayas", "Embroidered Abaya", "Lightweight abaya with handmade embroidery.", 1850, ProductStatuses.Active, null),
        Product("a-prod-scarf", "tenant-a", "a-cat-accessories", "Chiffon Scarf", null, 220, ProductStatuses.Active, null),
        Product("a-prod-draft", "tenant-a", "a-cat-dresses", "Summer Floral Dress", "Coming soon.", 980, ProductStatuses.Draft, null),
        Product("a-prod-inactive", "tenant-a", "a-cat-abayas", "Old Cut Abaya", null, 1200, ProductStatuses.Inactive, null),
        Product("a-prod-deleted", "tenant-a", "a-cat-dresses", "Deleted Test Product", null, 500, ProductStatuses.Active, SeedIds.DeletedAt),
        Product("b-prod-hoodie", "tenant-b", "b-cat-hoodies", "Oversized Cairo Hoodie", "Heavy cotton hoodie.", 1250, ProductStatuses.Active, null),
        Product("b-prod-tee", "tenant-b", "b-cat-tshirts", "Downtown Graphic Tee", "Unisex tee.", 520, ProductStatuses.Active, null),
        Product("b-prod-cap", "tenant-b", "b-cat-caps", "Street Logo Cap", null, 350, ProductStatuses.Draft, null),
        Product("b-prod-inactive", "tenant-b", "b-cat-tshirts", "Old Drop Tee", null, 420, ProductStatuses.Inactive, null)
    ];

    private static Product Product(string id, string tenant, string category, string name, string? description, decimal price, string status, DateTimeOffset? deletedAt) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        CategoryId = SeedIds.Id(category),
        Name = name,
        Description = description,
        BasePrice = price,
        Status = status,
        DeletedAt = deletedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt,
        CreatedBy = SeedIds.Id("platform-admin"),
        UpdatedBy = SeedIds.Id("platform-admin")
    };
}
