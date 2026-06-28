namespace TagerAI.DAL.Data.Models;

public class RefreshToken : IAuditableEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Token { get; set; } = null!;

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? RevokedAt { get; set; }

    public bool IsRevoked => RevokedAt.HasValue;

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
