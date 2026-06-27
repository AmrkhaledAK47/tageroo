using System.ComponentModel.DataAnnotations;

namespace TagerAI.DAL.Data.Models;

public class RefreshToken : IAuditableEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    [Required]
    [MaxLength(512)]
    public string Token { get; set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? RevokedAt { get; set; }

    public bool IsRevoked => RevokedAt.HasValue;

    public ApplicationUser User { get; set; } = null!;
    public Guid? CreatedBy { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public Guid? UpdatedBy { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
}
