using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Data.Models;

public class Product : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid? CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal BasePrice { get; set; }

    public string Status { get; set; } = ProductStatuses.Active;

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Category? Category { get; set; }

    public ICollection<ProductVariant> Variants { get; set; } = new HashSet<ProductVariant>();
}
