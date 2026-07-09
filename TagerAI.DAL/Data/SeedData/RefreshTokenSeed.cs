using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class RefreshTokenSeed
{
    public static readonly RefreshToken[] Data =
    [
        Token("rt-a-owner", "a-owner", "demo-refresh-token-a-owner", SeedIds.UpdatedAt.AddDays(7), null),
        Token("rt-b-owner", "b-owner", "demo-refresh-token-b-owner", SeedIds.UpdatedAt.AddDays(7), SeedIds.UpdatedAt.AddDays(-1))
    ];

    private static RefreshToken Token(string id, string user, string token, DateTimeOffset expiresAt, DateTimeOffset? revokedAt) => new()
    {
        Id = SeedIds.Id(id),
        UserId = SeedIds.Id(user),
        Token = token,
        ExpiresAt = expiresAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt,
        RevokedAt = revokedAt,
        CreatedBy = SeedIds.Id("platform-admin"),
        UpdatedBy = SeedIds.Id("platform-admin")
    };
}
