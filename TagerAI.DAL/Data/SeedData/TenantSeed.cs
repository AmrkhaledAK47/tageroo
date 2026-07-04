using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class TenantSeed
{
    public static readonly Guid Tenant1Id = DeterministicGuid.Create("tenant-1");
    public static readonly Guid Tenant2Id = DeterministicGuid.Create("tenant-2");

    public static readonly List<Tenant> Data = new()
    {
        new Tenant
        {
            Id = Tenant1Id,
            StoreName = "Urban Wear",
            Slug = "urban-wear",
            Status = TenantStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new Tenant
        {
            Id = Tenant2Id,
            StoreName = "Elegance Accessories",
            Slug = "elegance-accessories",
            Status = TenantStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }
    };
}
