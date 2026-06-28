using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Data.Models;

public class ProductVariant : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid ProductId { get; set; }

    public string? Sku { get; set; }

    public string? Color { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string Status { get; set; } = ProductStatuses.Active;

    public int LowStockThreshold { get; set; } = 5;

    public string Images { get; set; } = "[]";

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Product Product { get; set; } = null!;

    public ICollection<ProductVariantSizeStock> SizeStocks { get; set; } = new HashSet<ProductVariantSizeStock>();
}
