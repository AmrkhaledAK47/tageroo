using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TagerAI.DAL.Data.Models;

public class AppUser : IdentityUser<Guid>, IAuditableEntity
{
    public Guid TenantId { get; set; }

    [Required]
    [MaxLength(255)]
    public string DisplayName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset? EmailVerifiedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public ICollection<AppUserRole> UserRoles { get; set; } = new List<AppUserRole>();
    public Guid? CreatedBy { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public Guid? UpdatedBy { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
}
