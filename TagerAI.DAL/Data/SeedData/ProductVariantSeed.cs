using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ProductVariantSeed
{
    public static readonly List<ProductVariant> Data;

    static ProductVariantSeed()
    {
        Data = new List<ProductVariant>();

        var fixedDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var fashionColors = new[] { "Black", "White", "Navy Blue", "Heather Grey", "Olive Green" };
        var accessoriesColors = new[] { "Gold", "Silver", "Rose Gold", "Space Grey", "Obsidian Black" };

        var t1Products = ProductSeed.Data.FindAll(p => p.TenantId == TenantSeed.Tenant1Id);
        var t2Products = ProductSeed.Data.FindAll(p => p.TenantId == TenantSeed.Tenant2Id);

        // Seed Tenant 1 (Fashion) Variants
        for (int pIndex = 0; pIndex < t1Products.Count; pIndex++)
        {
            var product = t1Products[pIndex];
            // Deterministic number of variants: 2, 3, or 4
            int variantCount = (pIndex % 3) + 2; 

            for (int vIndex = 0; vIndex < variantCount; vIndex++)
            {
                var color = fashionColors[vIndex % fashionColors.Length];
                var priceOffset = vIndex * 2.50m;
                var variantPrice = product.BasePrice + priceOffset;
                var cleanNameSym = product.Name.Replace(" ", "").Substring(0, Math.Min(product.Name.Length - 1, 3)).ToUpperInvariant();
                var sku = $"UW-{cleanNameSym}-{pIndex:D2}-{color.Substring(0, 3).ToUpperInvariant()}";

                var variantId = DeterministicGuid.Create($"t1-variant-{pIndex}-{vIndex}");

                var imagesJson = $"[\"https://images.unsplash.com/photo-{(1500000000000 + pIndex * 1000 + vIndex * 100)}?auto=format&fit=crop&w=600&q=80\"]";

                Data.Add(new ProductVariant
                {
                    Id = variantId,
                    TenantId = TenantSeed.Tenant1Id,
                    ProductId = product.Id,
                    Sku = sku,
                    Color = color,
                    Description = $"Exclusive {color} edition of {product.Name}.",
                    Price = variantPrice,
                    Status = ProductStatuses.Active,
                    LowStockThreshold = 5,
                    Images = imagesJson,
                    CreatedAt = fixedDate,
                    UpdatedAt = fixedDate
                });
            }
        }

        // Seed Tenant 2 (Accessories) Variants
        for (int pIndex = 0; pIndex < t2Products.Count; pIndex++)
        {
            var product = t2Products[pIndex];
            // Deterministic number of variants: 2, 3, or 4
            int variantCount = (pIndex % 3) + 2;

            for (int vIndex = 0; vIndex < variantCount; vIndex++)
            {
                var color = accessoriesColors[vIndex % accessoriesColors.Length];
                var priceOffset = vIndex * 5.00m;
                var variantPrice = product.BasePrice + priceOffset;
                var cleanNameSym = product.Name.Replace(" ", "").Substring(0, Math.Min(product.Name.Length - 1, 3)).ToUpperInvariant();
                var sku = $"EA-{cleanNameSym}-{pIndex:D2}-{color.Substring(0, 3).ToUpperInvariant()}";

                var variantId = DeterministicGuid.Create($"t2-variant-{pIndex}-{vIndex}");

                var imagesJson = $"[\"https://images.unsplash.com/photo-{(1600000000000 + pIndex * 1000 + vIndex * 100)}?auto=format&fit=crop&w=600&q=80\"]";

                Data.Add(new ProductVariant
                {
                    Id = variantId,
                    TenantId = TenantSeed.Tenant2Id,
                    ProductId = product.Id,
                    Sku = sku,
                    Color = color,
                    Description = $"Elegant {color} edition of {product.Name}.",
                    Price = variantPrice,
                    Status = ProductStatuses.Active,
                    LowStockThreshold = 3,
                    Images = imagesJson,
                    CreatedAt = fixedDate,
                    UpdatedAt = fixedDate
                });
            }
        }
    }
}
