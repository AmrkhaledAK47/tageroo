namespace TagerAI.DAL.Data.Models;

public class Customer : ITenantScoped, IHasTimestamps, ISoftDeletable
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Notes { get; set; }

    public int TotalOrders { get; set; }

    public DateTimeOffset? LastActiveAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
    // "manual" | "ai" | null (null = field was never set by anyone yet)
    public string? NameSource { get; set; }
    public string? PhoneSource { get; set; }
    public string? AddressSource { get; set; }
    public string? NotesSource { get; set; }
    public string? NotesEn { get; set; }
    public string? NotesAr { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public ICollection<CustomerChannel> Channels { get; set; } = new HashSet<CustomerChannel>();

    public ICollection<CustomerTagRelation> TagRelations { get; set; } = new HashSet<CustomerTagRelation>();

    public ICollection<Conversation> Conversations { get; set; } = new HashSet<Conversation>();

    public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
}
