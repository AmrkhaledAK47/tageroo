using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class ActivityLogSeed
{
    public static readonly ActivityLog[] Data =
    [
        Log("activity-a-1", "tenant-a", "a-owner", "seed.created", "tenant", "tenant-a", "{\"source\":\"static_seed\"}"),
        Log("activity-a-2", "tenant-a", "a-agent-1", "order.status_changed", "order", "a-order-5", "{\"to\":\"shipped\"}"),
        Log("activity-b-1", "tenant-b", "b-owner", "seed.created", "tenant", "tenant-b", "{\"source\":\"static_seed\"}")
    ];

    private static ActivityLog Log(string id, string tenant, string user, string action, string entityType, string entityId, string metadata) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        UserId = SeedIds.Id(user),
        Action = action,
        EntityType = entityType,
        EntityId = SeedIds.Id(entityId),
        Metadata = metadata,
        CreatedAt = SeedIds.UpdatedAt
    };
}
