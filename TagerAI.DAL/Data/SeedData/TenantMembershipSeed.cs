using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class TenantMembershipSeed
{
    public static readonly TenantMembership[] Data =
    [
        Membership("a-owner-membership", "tenant-a", "a-owner", TenantRoles.Owner, MembershipStatuses.Active),
        Membership("a-agent-1-membership", "tenant-a", "a-agent-1", TenantRoles.Agent, MembershipStatuses.Active),
        Membership("a-agent-2-membership", "tenant-a", "a-agent-2", TenantRoles.Agent, MembershipStatuses.Invited),
        Membership("a-viewer-membership", "tenant-a", "a-viewer", TenantRoles.Viewer, MembershipStatuses.Active),
        Membership("agency-cross-membership", "tenant-a", "b-owner", TenantRoles.Viewer, MembershipStatuses.Active),
        Membership("a-removed-membership", "tenant-a", "removed-agent", TenantRoles.Agent, MembershipStatuses.Suspended),
        Membership("b-owner-membership", "tenant-b", "b-owner", TenantRoles.Owner, MembershipStatuses.Active),
        Membership("b-agent-membership", "tenant-b", "b-agent", TenantRoles.Agent, MembershipStatuses.Active),
        Membership("c-owner-membership", "tenant-c", "c-owner", TenantRoles.Owner, MembershipStatuses.Active)
    ];

    private static TenantMembership Membership(string id, string tenant, string user, string role, string status) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        UserId = SeedIds.Id(user),
        Role = role,
        Status = status,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt,
        CreatedBy = SeedIds.Id("platform-admin"),
        UpdatedBy = SeedIds.Id("platform-admin")
    };
}
