using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class CustomerTagSeed
{
    // Tenant 1 Tags
    public static readonly Guid T1TagVip = DeterministicGuid.Create("t1-tag-vip");
    public static readonly Guid T1TagFrequent = DeterministicGuid.Create("t1-tag-frequent");
    public static readonly Guid T1TagRefund = DeterministicGuid.Create("t1-tag-refund");
    public static readonly Guid T1TagNew = DeterministicGuid.Create("t1-tag-new");

    // Tenant 2 Tags
    public static readonly Guid T2TagVip = DeterministicGuid.Create("t2-tag-vip");
    public static readonly Guid T2TagFrequent = DeterministicGuid.Create("t2-tag-frequent");
    public static readonly Guid T2TagInfluencer = DeterministicGuid.Create("t2-tag-influencer");
    public static readonly Guid T2TagNew = DeterministicGuid.Create("t2-tag-new");

    public static readonly List<CustomerTag> Data = new()
    {
        // Tenant 1
        new CustomerTag
        {
            Id = T1TagVip,
            TenantId = TenantSeed.Tenant1Id,
            Name = "VIP",
            Color = "#FFD700", // Gold
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new CustomerTag
        {
            Id = T1TagFrequent,
            TenantId = TenantSeed.Tenant1Id,
            Name = "Frequent Buyer",
            Color = "#28A745", // Green
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new CustomerTag
        {
            Id = T1TagRefund,
            TenantId = TenantSeed.Tenant1Id,
            Name = "Refund Risk",
            Color = "#DC3545", // Red
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new CustomerTag
        {
            Id = T1TagNew,
            TenantId = TenantSeed.Tenant1Id,
            Name = "New Customer",
            Color = "#007BFF", // Blue
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },

        // Tenant 2
        new CustomerTag
        {
            Id = T2TagVip,
            TenantId = TenantSeed.Tenant2Id,
            Name = "VIP",
            Color = "#FFD700", // Gold
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new CustomerTag
        {
            Id = T2TagFrequent,
            TenantId = TenantSeed.Tenant2Id,
            Name = "Frequent Buyer",
            Color = "#28A745", // Green
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new CustomerTag
        {
            Id = T2TagInfluencer,
            TenantId = TenantSeed.Tenant2Id,
            Name = "Influencer",
            Color = "#E83E8C", // Pink
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new CustomerTag
        {
            Id = T2TagNew,
            TenantId = TenantSeed.Tenant2Id,
            Name = "New Customer",
            Color = "#007BFF", // Blue
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }
    };
}
