using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class ProductVariantStockSeed
{
    public static readonly ProductVariantSizeStock[] Data =
    [
        Stock("stk-a-black-s", "tenant-a", "a-var-black-dress-black", "S", 8),
        Stock("stk-a-black-m", "tenant-a", "a-var-black-dress-black", "M", 2),
        Stock("stk-a-black-l", "tenant-a", "a-var-black-dress-black", "L", 0),
        Stock("stk-a-red-m", "tenant-a", "a-var-black-dress-red", "M", 12),
        Stock("stk-a-abaya-m", "tenant-a", "a-var-abaya-navy", "M", 4),
        Stock("stk-a-abaya-l", "tenant-a", "a-var-abaya-navy", "L", 10),
        Stock("stk-a-scarf-one", "tenant-a", "a-var-scarf-beige", "One Size", 30),
        Stock("stk-b-hoodie-m", "tenant-b", "b-var-hoodie-grey", "M", 7),
        Stock("stk-b-hoodie-l", "tenant-b", "b-var-hoodie-grey", "L", 1),
        Stock("stk-b-hoodie-black-m", "tenant-b", "b-var-hoodie-black", "M", 0),
        Stock("stk-b-tee-s", "tenant-b", "b-var-tee-white", "S", 18),
        Stock("stk-b-tee-m", "tenant-b", "b-var-tee-white", "M", 20)
    ];

    private static ProductVariantSizeStock Stock(string id, string tenant, string variant, string size, int quantity) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        ProductVariantId = SeedIds.Id(variant),
        SizeLabel = size,
        StockQuantity = quantity,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt
    };
}
