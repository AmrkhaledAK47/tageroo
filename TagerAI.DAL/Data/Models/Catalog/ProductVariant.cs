using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.DAL.Data.Models;

/// <summary>
/// A single image associated with a <see cref="ProductVariant"/>.
/// Stored as a JSONB array in the database via a ValueConverter.
/// </summary>
public class VariantImage
{
    public string Url { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
}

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

    /// <summary>
    /// Ordered list of images for this variant.
    /// Serialized to/from the <c>images</c> JSONB column via a ValueConverter.
    /// </summary>
    public List<VariantImage> Images { get; set; } = new();

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Product Product { get; set; } = null!;

    public ICollection<ProductVariantSizeStock> SizeStocks { get; set; } = new HashSet<ProductVariantSizeStock>();
}
