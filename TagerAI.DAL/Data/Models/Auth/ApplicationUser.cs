using Microsoft.AspNetCore.Identity;

namespace TagerAI.DAL.Data.Models;

public class ApplicationUser : IdentityUser<Guid>, IHasTimestamps, ISoftDeletable
{
    public string Name { get; set; } = null!;

    public DateTimeOffset? LastLoginAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<TenantMembership> Memberships { get; set; } = new HashSet<TenantMembership>();

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new HashSet<RefreshToken>();

    public ICollection<Conversation> AssignedConversations { get; set; } = new HashSet<Conversation>();

    public ICollection<Order> AssignedOrders { get; set; } = new HashSet<Order>();

    public ICollection<Notification> Notifications { get; set; } = new HashSet<Notification>();
}
