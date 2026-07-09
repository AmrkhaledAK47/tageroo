using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ProductVariantSeed
{
    public static readonly ProductVariant[] Data =
    [
        Variant("a-var-black-dress-black", "tenant-a", "a-prod-black-dress", "DRS-BLK-001", "Black", 1450, ProductStatuses.Active, Images("black-dress", true), null),
        Variant("a-var-black-dress-red", "tenant-a", "a-prod-black-dress", "DRS-RED-001", "Burgundy", 1490, ProductStatuses.Active, Images("red-dress", false), null),
        Variant("a-var-abaya-navy", "tenant-a", "a-prod-abaya", "ABY-NVY-001", "Navy", 1850, ProductStatuses.Active, Images("navy-abaya", true), null),
        Variant("a-var-scarf-beige", "tenant-a", "a-prod-scarf", "SCF-BGE-001", "Beige", 220, ProductStatuses.Active, "[]", null),
        Variant("a-var-draft", "tenant-a", "a-prod-draft", "DRS-FLR-001", "Floral", 980, ProductStatuses.Draft, "[]", null),
        Variant("a-var-deleted", "tenant-a", "a-prod-deleted", "DEL-001", "Test", 500, ProductStatuses.Active, "[]", SeedIds.DeletedAt),
        Variant("b-var-hoodie-grey", "tenant-b", "b-prod-hoodie", "HD-GRY-001", "Grey", 1250, ProductStatuses.Active, Images("grey-hoodie", true), null),
        Variant("b-var-hoodie-black", "tenant-b", "b-prod-hoodie", "HD-BLK-001", "Black", 1290, ProductStatuses.Active, "[]", null),
        Variant("b-var-tee-white", "tenant-b", "b-prod-tee", "TEE-WHT-001", "White", 520, ProductStatuses.Active, "[]", null),
        Variant("b-var-cap", "tenant-b", "b-prod-cap", "CAP-BLK-001", "Black", 350, ProductStatuses.Draft, "[]", null)
    ];

    private static ProductVariant Variant(string id, string tenant, string product, string sku, string color, decimal price, string status, string images, DateTimeOffset? deletedAt) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        ProductId = SeedIds.Id(product),
        Sku = sku,
        Color = color,
        Description = color + " colorway",
        Price = price,
        Status = status,
        LowStockThreshold = 5,
        Images = images,
        DeletedAt = deletedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt,
        CreatedBy = SeedIds.Id("platform-admin"),
        UpdatedBy = SeedIds.Id("platform-admin")
    };

    private static string Images(string key, bool multiple) => multiple
        ? $"[{{\"url\":\"https://cdn.tagerai.local/demo/{key}-front.jpg\",\"is_primary\":true}},{{\"url\":\"https://cdn.tagerai.local/demo/{key}-back.jpg\",\"is_primary\":false}}]"
        : $"[{{\"url\":\"https://cdn.tagerai.local/demo/{key}.jpg\",\"is_primary\":true}}]";
}
