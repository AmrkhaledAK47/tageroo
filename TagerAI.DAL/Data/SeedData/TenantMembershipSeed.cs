using System;
using System.Collections.Generic;
using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class TenantMembershipSeed
{
    public static readonly List<TenantMembership> Data = new()
    {
        // Tenant 1 Members
        new TenantMembership
        {
            Id = DeterministicGuid.Create("t1-membership-owner"),
            TenantId = TenantSeed.Tenant1Id,
            UserId = UserSeed.T1OwnerId,
            Role = TenantRoles.Owner,
            Status = MembershipStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantMembership
        {
            Id = DeterministicGuid.Create("t1-membership-agent-1"),
            TenantId = TenantSeed.Tenant1Id,
            UserId = UserSeed.T1Agent1Id,
            Role = TenantRoles.Agent,
            Status = MembershipStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantMembership
        {
            Id = DeterministicGuid.Create("t1-membership-agent-2"),
            TenantId = TenantSeed.Tenant1Id,
            UserId = UserSeed.T1Agent2Id,
            Role = TenantRoles.Agent,
            Status = MembershipStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantMembership
        {
            Id = DeterministicGuid.Create("t1-membership-viewer"),
            TenantId = TenantSeed.Tenant1Id,
            UserId = UserSeed.T1ViewerId,
            Role = TenantRoles.Viewer,
            Status = MembershipStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },

        // Tenant 2 Members
        new TenantMembership
        {
            Id = DeterministicGuid.Create("t2-membership-owner"),
            TenantId = TenantSeed.Tenant2Id,
            UserId = UserSeed.T2OwnerId,
            Role = TenantRoles.Owner,
            Status = MembershipStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantMembership
        {
            Id = DeterministicGuid.Create("t2-membership-agent-1"),
            TenantId = TenantSeed.Tenant2Id,
            UserId = UserSeed.T2Agent1Id,
            Role = TenantRoles.Agent,
            Status = MembershipStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantMembership
        {
            Id = DeterministicGuid.Create("t2-membership-agent-2"),
            TenantId = TenantSeed.Tenant2Id,
            UserId = UserSeed.T2Agent2Id,
            Role = TenantRoles.Agent,
            Status = MembershipStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantMembership
        {
            Id = DeterministicGuid.Create("t2-membership-viewer"),
            TenantId = TenantSeed.Tenant2Id,
            UserId = UserSeed.T2ViewerId,
            Role = TenantRoles.Viewer,
            Status = MembershipStatuses.Active,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }
    };
}
