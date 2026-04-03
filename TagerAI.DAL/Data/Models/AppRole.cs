using Microsoft.AspNetCore.Identity;

namespace TagerAI.DAL.Data.Models;

public class AppRole : IdentityRole<Guid>
{
    public ICollection<AppUserRole> UserRoles { get; set; } = new List<AppUserRole>();
}
