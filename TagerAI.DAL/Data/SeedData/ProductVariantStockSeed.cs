using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class ProductVariantStockSeed
{
    public static readonly List<ProductVariantSizeStock> Data;

    static ProductVariantStockSeed()
    {
        Data = new List<ProductVariantSizeStock>();

        var fixedDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var fashionSizes = new[] { "XS", "S", "M", "L", "XL" };

        var allVariants = ProductVariantSeed.Data;

        for (int i = 0; i < allVariants.Count; i++)
        {
            var variant = allVariants[i];

            if (variant.TenantId == TenantSeed.Tenant1Id) // Fashion
            {
                for (int sVal = 0; sVal < fashionSizes.Length; sVal++)
                {
                    var size = fashionSizes[sVal];
                    // Deterministic stock quantity
                    var stockQty = 15 + ((i + sVal) % 7) * 8; // stock from 15 to 63

                    Data.Add(new ProductVariantSizeStock
                    {
                        Id = DeterministicGuid.Create($"stock-{variant.Id}-{size}"),
                        TenantId = TenantSeed.Tenant1Id,
                        ProductVariantId = variant.Id,
                        SizeLabel = size,
                        StockQuantity = stockQty,
                        CreatedAt = fixedDate,
                        UpdatedAt = fixedDate
                    });
                }
            }
            else // Accessories
            {
                var stockQty = 10 + (i % 5) * 5; // stock from 10 to 30

                Data.Add(new ProductVariantSizeStock
                {
                    Id = DeterministicGuid.Create($"stock-{variant.Id}-Default"),
                    TenantId = TenantSeed.Tenant2Id,
                    ProductVariantId = variant.Id,
                    SizeLabel = "Default",
                    StockQuantity = stockQty,
                    CreatedAt = fixedDate,
                    UpdatedAt = fixedDate
                });
            }
        }
    }
}
