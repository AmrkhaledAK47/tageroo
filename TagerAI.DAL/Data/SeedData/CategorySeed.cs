using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class CategorySeed
{
    // Tenant 1 (Fashion) Categories
    public static readonly Guid T1CatMenTShirts = DeterministicGuid.Create("t1-category-men-tshirts");
    public static readonly Guid T1CatHoodies = DeterministicGuid.Create("t1-category-hoodies");
    public static readonly Guid T1CatJeans = DeterministicGuid.Create("t1-category-jeans");
    public static readonly Guid T1CatShoes = DeterministicGuid.Create("t1-category-shoes");
    public static readonly Guid T1CatJackets = DeterministicGuid.Create("t1-category-jackets");
    public static readonly Guid T1CatPants = DeterministicGuid.Create("t1-category-pants");
    public static readonly Guid T1CatShorts = DeterministicGuid.Create("t1-category-shorts");
    public static readonly Guid T1CatWomens = DeterministicGuid.Create("t1-category-womens");

    // Tenant 2 (Accessories) Categories
    public static readonly Guid T2CatNecklaces = DeterministicGuid.Create("t2-category-necklaces");
    public static readonly Guid T2CatBracelets = DeterministicGuid.Create("t2-category-bracelets");
    public static readonly Guid T2CatRings = DeterministicGuid.Create("t2-category-rings");
    public static readonly Guid T2CatWatches = DeterministicGuid.Create("t2-category-watches");
    public static readonly Guid T2CatWallets = DeterministicGuid.Create("t2-category-wallets");
    public static readonly Guid T2CatBags = DeterministicGuid.Create("t2-category-bags");
    public static readonly Guid T2CatSunglasses = DeterministicGuid.Create("t2-category-sunglasses");
    public static readonly Guid T2CatHair = DeterministicGuid.Create("t2-category-hair");
    public static readonly Guid T2CatPhone = DeterministicGuid.Create("t2-category-phone");

    public static readonly List<Category> Data = new()
    {
        // Tenant 1
        new Category { Id = T1CatMenTShirts, TenantId = TenantSeed.Tenant1Id, Name = "Men T-Shirts", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T1CatHoodies, TenantId = TenantSeed.Tenant1Id, Name = "Hoodies", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T1CatJeans, TenantId = TenantSeed.Tenant1Id, Name = "Jeans", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T1CatShoes, TenantId = TenantSeed.Tenant1Id, Name = "Shoes", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T1CatJackets, TenantId = TenantSeed.Tenant1Id, Name = "Jackets", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T1CatPants, TenantId = TenantSeed.Tenant1Id, Name = "Pants", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T1CatShorts, TenantId = TenantSeed.Tenant1Id, Name = "Shorts", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T1CatWomens, TenantId = TenantSeed.Tenant1Id, Name = "Women's Collection", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },

        // Tenant 2
        new Category { Id = T2CatNecklaces, TenantId = TenantSeed.Tenant2Id, Name = "Necklaces", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T2CatBracelets, TenantId = TenantSeed.Tenant2Id, Name = "Bracelets", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T2CatRings, TenantId = TenantSeed.Tenant2Id, Name = "Rings", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T2CatWatches, TenantId = TenantSeed.Tenant2Id, Name = "Watches", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T2CatWallets, TenantId = TenantSeed.Tenant2Id, Name = "Wallets", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T2CatBags, TenantId = TenantSeed.Tenant2Id, Name = "Bags", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T2CatSunglasses, TenantId = TenantSeed.Tenant2Id, Name = "Sunglasses", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T2CatHair, TenantId = TenantSeed.Tenant2Id, Name = "Hair Accessories", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
        new Category { Id = T2CatPhone, TenantId = TenantSeed.Tenant2Id, Name = "Phone Accessories", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) }
    };
}
