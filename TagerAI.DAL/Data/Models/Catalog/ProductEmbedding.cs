using Pgvector;

namespace TagerAI.DAL.Data.Models;

/// <summary>
/// Stores the pgvector embedding for a single <see cref="ProductVariant"/>.
/// One row per variant (enforced by the UNIQUE constraint on <c>product_variant_id</c>).
/// The future embedding pipeline (US-2) will upsert against that constraint rather
/// than inserting a new row on each refresh.
///
/// This is derived data — not a source-of-truth record — so there is intentionally
/// no soft-delete (<c>deleted_at</c>) column.  Rows are dropped when the corresponding
/// variant is deleted (ON DELETE CASCADE).
/// </summary>
public class ProductEmbedding : ITenantScoped, IHasTimestamps
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    /// <summary>FK → product_variants.id</summary>
    public Guid ProductVariantId { get; set; }

    /// <summary>
    /// 1 536-dimensional embedding vector produced from:
    /// product name + description + category + variant colour.
    /// Size is fixed to match the Azure OpenAI text-embedding-3-small output dimension.
    /// </summary>
    public Vector Embedding { get; set; } = null!;

    /// <summary>
    /// Denormalized flag to indicate if both the Product and Variant are active.
    /// Enables high-performance filtering during vector similarity search without JOINs.
    /// </summary>
    public bool IsActive { get; set; }

    // IHasTimestamps — only UpdatedAt is meaningful here (no CreatedBy / audit trail).
    // CreatedAt is present because IHasTimestamps requires it and SaveChangesAsync stamps it.
    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    // Navigation properties
    public Tenant Tenant { get; set; } = null!;

    public ProductVariant ProductVariant { get; set; } = null!;
}
