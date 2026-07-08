using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ChannelSeed
{
    public static readonly Guid T1InstagramChannelId = DeterministicGuid.Create("t1-instagram-channel");
    public static readonly Guid T2InstagramChannelId = DeterministicGuid.Create("t2-instagram-channel");

    public static readonly List<Channel> Data = new()
    {
        new Channel
        {
            Id = T1InstagramChannelId,
            TenantId = TenantSeed.Tenant1Id,
            Type = ChannelTypes.Instagram,
            ExternalAccountId = "ig_urbanwear_official",
            AccessToken = "EAABw4g07314BAOKmHsdg87H23Jhskdjfhsdkjfhsiuyrefsdgfbsd7823gd8gf73qg",
            RefreshToken = "REFRESH_ig_urbanwear_official",
            TokenExpiresAt = new DateTimeOffset(2028, 1, 1, 0, 0, 0, TimeSpan.Zero),
            Status = ChannelStatuses.Connected,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new Channel
        {
            Id = T2InstagramChannelId,
            TenantId = TenantSeed.Tenant2Id,
            Type = ChannelTypes.Instagram,
            ExternalAccountId = "ig_elegance_accessories",
            AccessToken = "EAABw4g07314BAOKmHsdg87H23Jhskdjfhsdkjfhsiuyrefsdgfbsd7823gd8gf73qp",
            RefreshToken = "REFRESH_ig_elegance_accessories",
            TokenExpiresAt = new DateTimeOffset(2028, 1, 1, 0, 0, 0, TimeSpan.Zero),
            Status = ChannelStatuses.Connected,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }
    };
}
