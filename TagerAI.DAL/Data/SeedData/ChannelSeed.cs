using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ChannelSeed
{
    public static readonly Channel[] Data =
    [
        Channel("a-channel", "tenant-a", "ig_hanout_el_banat", ChannelStatuses.Connected, SeedIds.UpdatedAt.AddDays(50), null),
        Channel("b-channel", "tenant-b", "ig_cairo_street_lab", ChannelStatuses.Expired, SeedIds.UpdatedAt.AddDays(-2), null),
        Channel("c-channel", "tenant-c", "ig_alex_accessories", ChannelStatuses.Disconnected, null, null),
        Channel("a-error-channel", "tenant-a", "ig_hanout_backup_error", ChannelStatuses.Error, null, SeedIds.DeletedAt)
    ];

    private static Channel Channel(string id, string tenant, string externalAccountId, string status, DateTimeOffset? expiresAt, DateTimeOffset? deletedAt) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        Type = ChannelTypes.Instagram,
        ExternalAccountId = externalAccountId,
        DisplayName = externalAccountId.StartsWith("ig_", StringComparison.Ordinal)
            ? externalAccountId[3..]
            : externalAccountId,
        AccessToken = "fake_enc_access_token_" + id,
        RefreshToken = "fake_enc_refresh_token_" + id,
        TokenExpiresAt = expiresAt,
        Status = status,
        DeletedAt = deletedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt,
        CreatedBy = SeedIds.Id("platform-admin"),
        UpdatedBy = SeedIds.Id("platform-admin")
    };
}
