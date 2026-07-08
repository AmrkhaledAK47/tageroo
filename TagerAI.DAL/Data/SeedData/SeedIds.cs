using System.Security.Cryptography;
using System.Text;

namespace TagerAI.DAL.Data.SeedData;

public static class SeedIds
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 7, 1, 9, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset UpdatedAt = new(2026, 7, 7, 9, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset DeletedAt = new(2026, 7, 6, 9, 0, 0, TimeSpan.Zero);

    public const string DemoPasswordHash = "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==";

    public static Guid Id(string value)
    {
        var bytes = MD5.HashData(Encoding.UTF8.GetBytes("tagerai-static-seed:" + value));
        return new Guid(bytes);
    }
}
