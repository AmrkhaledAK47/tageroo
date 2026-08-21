using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class UserSeed
{
    public static readonly ApplicationUser[] Data =
    [
        User("platform-admin", "TagerAI Platform Admin", "platform.admin@tagerai.local", "+20 100 000 0001", true),
        User("a-owner", "Salma Hassan", "salma@hanoutelbanat.local", "+20 100 111 2233", true),
        User("a-agent-1", "Yara Mahmoud", "yara@hanoutelbanat.local", "+20 101 333 4455", false),
        User("a-agent-2", "Mariam Tarek", "mariam.invited@hanoutelbanat.local", null, false),
        User("a-viewer", "Omar Analytics", "omar.viewer@agency.local", "+20 102 222 3344", false),
        User("b-owner", "Karim Adel", "karim@cairostreet.local", "+20 120 444 5566", false),
        User("b-agent", "Nadine Samy", "nadine@cairostreet.local", "+20 111 777 8899", false),
        User("c-owner", "Laila Nabil", "laila@alexaccessories.local", "+20 122 888 9900", false),
        User("removed-agent", "Removed Agent", "removed.agent@hanoutelbanat.local", "+20 155 000 1111", false, SeedIds.DeletedAt)
    ];

    private static ApplicationUser User(string id, string name, string email, string? phone, bool twoFactor, DateTimeOffset? deletedAt = null) => new()
    {
        Id = SeedIds.Id(id),
        Name = name,
        UserName = email,
        NormalizedUserName = email.ToUpperInvariant(),
        Email = email,
        NormalizedEmail = email.ToUpperInvariant(),
        EmailConfirmed = true,
        PasswordHash = SeedIds.DemoPasswordHash,
        SecurityStamp = SeedIds.Id(id + "-security").ToString("N"),
        ConcurrencyStamp = SeedIds.Id(id + "-concurrency").ToString(),
        PhoneNumber = phone,
        PhoneNumberConfirmed = phone is not null,
        TwoFactorEnabled = twoFactor,
        LockoutEnabled = true,
        AccessFailedCount = 0,
        LastLoginAt = deletedAt is null ? SeedIds.UpdatedAt.AddHours(-3) : null,
        DeletedAt = deletedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt
    };
}
