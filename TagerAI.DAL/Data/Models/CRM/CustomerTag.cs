namespace TagerAI.DAL.Data.Models;

public class CustomerTag : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string Name { get; set; } = null!;

    public string Color { get; set; } = null!;

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public ICollection<CustomerTagRelation> CustomerRelations { get; set; } = new HashSet<CustomerTagRelation>();
}
