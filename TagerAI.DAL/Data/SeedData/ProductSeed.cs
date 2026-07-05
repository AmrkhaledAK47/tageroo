using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ProductSeed
{
    public static readonly List<Product> Data;

    static ProductSeed()
    {
        Data = new List<Product>();

        var fixedDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        // ==========================================
        // TENANT 1: URBAN WEAR (FASHION)
        // ==========================================
        var t1Specs = new List<(string Name, decimal Price, Guid CatId)>
        {
            // Men T-Shirts
            ("Classic Crewneck Tee", 19.99m, CategorySeed.T1CatMenTShirts),
            ("Vintage Graphic T-Shirt", 24.99m, CategorySeed.T1CatMenTShirts),
            ("Slim Fit V-Neck Shirt", 19.99m, CategorySeed.T1CatMenTShirts),
            ("Premium Cotton Tee", 29.99m, CategorySeed.T1CatMenTShirts),
            ("Oversized Heavyweight Tee", 34.99m, CategorySeed.T1CatMenTShirts),
            // Hoodies
            ("Essential Fleece Hoodie", 49.99m, CategorySeed.T1CatHoodies),
            ("Full-Zip Urban Hoodie", 54.99m, CategorySeed.T1CatHoodies),
            ("Streetwear Oversized Hoodie", 59.99m, CategorySeed.T1CatHoodies),
            ("Lightweight Active Hoodie", 44.99m, CategorySeed.T1CatHoodies),
            ("Tie-Dye Pullover Hoodie", 64.99m, CategorySeed.T1CatHoodies),
            // Jeans
            ("Slim Fit Stretch Jeans", 59.99m, CategorySeed.T1CatJeans),
            ("Regular Straight Jeans", 49.99m, CategorySeed.T1CatJeans),
            ("Ripped Streetwear Jeans", 69.99m, CategorySeed.T1CatJeans),
            ("Classic Bootcut Jeans", 54.99m, CategorySeed.T1CatJeans),
            ("Relaxed Tapered Jeans", 59.99m, CategorySeed.T1CatJeans),
            // Shoes
            ("Retro Canvas Sneakers", 39.99m, CategorySeed.T1CatShoes),
            ("Running Sports Shoes", 79.99m, CategorySeed.T1CatShoes),
            ("Classic Leather Loafers", 89.99m, CategorySeed.T1CatShoes),
            ("High-Top Skate Shoes", 69.99m, CategorySeed.T1CatShoes),
            ("Casual Slip-On Shoes", 34.99m, CategorySeed.T1CatShoes),
            // Jackets
            ("Classic Denim Jacket", 69.99m, CategorySeed.T1CatJackets),
            ("Waterproof Windbreaker", 59.99m, CategorySeed.T1CatJackets),
            ("Faux Leather Moto Jacket", 99.99m, CategorySeed.T1CatJackets),
            ("Insulated Bomber Jacket", 79.99m, CategorySeed.T1CatJackets),
            ("Warm Winter Parka", 149.99m, CategorySeed.T1CatJackets),
            // Pants
            ("Classic Chino Pants", 44.99m, CategorySeed.T1CatPants),
            ("Cargo Utility Pants", 49.99m, CategorySeed.T1CatPants),
            ("Slim Fit Jogger Pants", 39.99m, CategorySeed.T1CatPants),
            ("Smart Casual Trousers", 54.99m, CategorySeed.T1CatPants),
            ("Plaid Streetwear Pants", 49.99m, CategorySeed.T1CatPants),
            // Shorts
            ("Casual Chino Shorts", 29.99m, CategorySeed.T1CatShorts),
            ("Active Training Shorts", 24.99m, CategorySeed.T1CatShorts),
            ("Cargo Utility Shorts", 34.99m, CategorySeed.T1CatShorts),
            ("Classic Denim Shorts", 39.99m, CategorySeed.T1CatShorts),
            ("Lawn Sleep Shorts", 19.99m, CategorySeed.T1CatShorts),
            // Women's Collection
            ("Floral Summer Dress", 49.99m, CategorySeed.T1CatWomens),
            ("High-Waist Skinny Jeans", 59.99m, CategorySeed.T1CatWomens),
            ("Ribbed Knit Sweater", 44.99m, CategorySeed.T1CatWomens),
            ("Oversized Boyfriend Blazer", 79.99m, CategorySeed.T1CatWomens),
            ("Elegant Satin Blouse", 39.99m, CategorySeed.T1CatWomens)
        };

        for (int i = 0; i < t1Specs.Count; i++)
        {
            var item = t1Specs[i];
            Data.Add(new Product
            {
                Id = DeterministicGuid.Create($"t1-prod-{i}"),
                TenantId = TenantSeed.Tenant1Id,
                CategoryId = item.CatId,
                Name = item.Name,
                Description = $"High quality {item.Name.ToLower()} designed for durability and comfort.",
                BasePrice = item.Price,
                Status = ProductStatuses.Active,
                CreatedAt = fixedDate,
                UpdatedAt = fixedDate
            });
        }

        // ==========================================
        // TENANT 2: ELEGANCE ACCESSORIES (ACCESSORIES)
        // ==========================================
        var t2Specs = new List<(string Name, decimal Price, Guid CatId)>
        {
            // Necklaces
            ("Minimalist Gold Chain", 29.99m, CategorySeed.T2CatNecklaces),
            ("Silver Pendant Necklace", 34.99m, CategorySeed.T2CatNecklaces),
            ("Pearl Choker Necklace", 44.99m, CategorySeed.T2CatNecklaces),
            ("Layered Astrology Charm", 39.99m, CategorySeed.T2CatNecklaces),
            ("Heavy Cuban Link Chain", 59.99m, CategorySeed.T2CatNecklaces),
            // Bracelets
            ("Leather Wrap Bracelet", 19.99m, CategorySeed.T2CatBracelets),
            ("Beaded Healing Crystal Gold", 24.99m, CategorySeed.T2CatBracelets),
            ("Classic Silver Bangle", 49.99m, CategorySeed.T2CatBracelets),
            ("Stainless Steel Cuff", 29.99m, CategorySeed.T2CatBracelets),
            ("Handwoven Friendship Cord", 14.99m, CategorySeed.T2CatBracelets),
            // Rings
            ("Signet Crown Ring", 39.99m, CategorySeed.T2CatRings),
            ("Minimalist Band Set", 24.99m, CategorySeed.T2CatRings),
            ("Sterling Silver Spinner", 34.99m, CategorySeed.T2CatRings),
            ("Vintage Gemstone Ring", 49.99m, CategorySeed.T2CatRings),
            ("Crystal Statement Ring", 54.99m, CategorySeed.T2CatRings),
            // Watches
            ("Classic Leather Chronograph", 129.99m, CategorySeed.T2CatWatches),
            ("Minimalist Mesh Watch", 99.99m, CategorySeed.T2CatWatches),
            ("Rugged Sports Watch", 79.99m, CategorySeed.T2CatWatches),
            ("Elegant Automatic Gold Watch", 249.99m, CategorySeed.T2CatWatches),
            ("Vintage Square Case Watch", 119.99m, CategorySeed.T2CatWatches),
            // Wallets
            ("Bifold Leather Wallet", 39.99m, CategorySeed.T2CatWallets),
            ("Slim Card Holder", 19.99m, CategorySeed.T2CatWallets),
            ("Zipper Clutch Wallet", 49.99m, CategorySeed.T2CatWallets),
            ("Tactical Aluminum Wallet", 29.99m, CategorySeed.T2CatWallets),
            // Bags
            ("Canvas Backpack", 59.99m, CategorySeed.T2CatBags),
            ("Leather Tote Shoulder Bag", 89.99m, CategorySeed.T2CatBags),
            ("Sleek Crossbody Bag", 44.99m, CategorySeed.T2CatBags),
            ("Weekend Travel Duffle", 99.99m, CategorySeed.T2CatBags),
            ("Waist Utility Pack", 29.99m, CategorySeed.T2CatBags),
            // Sunglasses
            ("Classic Aviator Sunglasses", 49.99m, CategorySeed.T2CatSunglasses),
            ("Retro Wayfarer Glasses", 39.99m, CategorySeed.T2CatSunglasses),
            ("Geometric Metal Frame", 44.99m, CategorySeed.T2CatSunglasses),
            ("Sport Wrap-Around Glasses", 59.99m, CategorySeed.T2CatSunglasses),
            // Hair Accessories
            ("Satin Hair Scrunchie Pack", 9.99m, CategorySeed.T2CatHair),
            ("Turtle Shell Claw Clip", 12.99m, CategorySeed.T2CatHair),
            ("Pearl Decorated Headband", 19.99m, CategorySeed.T2CatHair),
            ("Velvet Ribbon Bow", 14.99m, CategorySeed.T2CatHair),
            // Phone Accessories
            ("Shockproof Silicone Case", 19.99m, CategorySeed.T2CatPhone),
            ("Magnetic Ring Holder", 14.99m, CategorySeed.T2CatPhone),
            ("Leather Card Pocket Sticker", 14.99m, CategorySeed.T2CatPhone),
            ("Braided Charging Lanyard", 24.99m, CategorySeed.T2CatPhone)
        };

        for (int i = 0; i < t2Specs.Count; i++)
        {
            var item = t2Specs[i];
            Data.Add(new Product
            {
                Id = DeterministicGuid.Create($"t2-prod-{i}"),
                TenantId = TenantSeed.Tenant2Id,
                CategoryId = item.CatId,
                Name = item.Name,
                Description = $"Elegant and durable {item.Name.ToLower()} crafted with high-quality materials to elevate your daily style.",
                BasePrice = item.Price,
                Status = ProductStatuses.Active,
                CreatedAt = fixedDate,
                UpdatedAt = fixedDate
            });
        }
    }
}
