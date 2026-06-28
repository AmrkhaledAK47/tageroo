namespace TagerAI.DAL.Data.Models;

public class Category : ITenantScoped, IHasTimestamps
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string Name { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public ICollection<Product> Products { get; set; } = new HashSet<Product>();
}
