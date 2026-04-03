using Microsoft.AspNetCore.Identity;

namespace TagerAI.DAL.Data.Models;

public class AppUserRole : IdentityUserRole<Guid>
{
    public DateTimeOffset AssignedAt { get; set; } = DateTimeOffset.UtcNow;

    public AppUser User { get; set; } = null!;

    public AppRole Role { get; set; } = null!;
}
