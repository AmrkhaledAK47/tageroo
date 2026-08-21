using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class TenantSeed
{
    public static readonly Tenant[] Data =
    [
        Tenant("tenant-a", "Hanout El Banat", "demo-hanout-el-banat", TenantStatuses.Active),
        Tenant("tenant-b", "Cairo Street Lab", "demo-cairo-street-lab", TenantStatuses.Active),
        Tenant("tenant-c", "Alex Accessories", "demo-alex-accessories", TenantStatuses.Suspended),
        Tenant("tenant-cancelled", "Cancelled Demo Store", "demo-cancelled-store", TenantStatuses.Cancelled, SeedIds.DeletedAt)
    ];

    private static Tenant Tenant(string id, string name, string slug, string status, DateTimeOffset? deletedAt = null) => new()
    {
        Id = SeedIds.Id(id),
        StoreName = name,
        Slug = slug,
        Status = status,
        DeletedAt = deletedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt,
        CreatedBy = SeedIds.Id("platform-admin"),
        UpdatedBy = SeedIds.Id("platform-admin")
    };
}
