using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Data.Models;

public class Tenant : IAuditableEntity
{
    public Guid Id { get; set; }

    public string StoreName { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string Status { get; set; } = TenantStatuses.Active;

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public ICollection<TenantMembership> Memberships { get; set; } = new HashSet<TenantMembership>();

    public ICollection<TenantFeature> Features { get; set; } = new HashSet<TenantFeature>();

    public ICollection<Channel> Channels { get; set; } = new HashSet<Channel>();

    public ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();

    public ICollection<Conversation> Conversations { get; set; } = new HashSet<Conversation>();

    public ICollection<Category> Categories { get; set; } = new HashSet<Category>();

    public ICollection<Product> Products { get; set; } = new HashSet<Product>();

    public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
}
