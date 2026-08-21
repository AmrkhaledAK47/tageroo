using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public interface IProductVariantSizeStockRepository
{
    /// <summary>
    /// Gets a single size-stock row by its identifier within the tenant.
    /// Tracked: the orchestrator may mutate stock quantity on the returned entity.
    /// </summary>
    Task<ProductVariantSizeStock?> GetByIdAsync(Guid tenantId, Guid id);

    /// <summary>
    /// Gets all size-stock rows for a variant within the tenant.
    /// Read-only: query is not tracked.
    /// </summary>
    Task<List<ProductVariantSizeStock>> GetByVariantIdAsync(Guid tenantId, Guid variantId);

    Task<ProductVariantSizeStock?> GetByLabelsAsync(Guid tenantId, string productName, string variantLabel, string sizeLabel);

    /// <summary>
    /// Checks whether a size label already exists for a variant, optionally excluding a
    /// specific size-stock id (used on update). Respects the UNIQUE(product_variant_id, size_label)
    /// constraint with a friendly orchestrator-level error instead of a raw DB exception.
    /// </summary>
    Task<bool> SizeLabelExistsAsync(Guid tenantId, Guid variantId, string sizeLabel, Guid? excludeId = null);

    /// <summary>
    /// Adds a size-stock row to the current unit of work. Does not call SaveChangesAsync.
    /// </summary>
    Task AddAsync(ProductVariantSizeStock sizeStock);

    /// <summary>
    /// Returns a dictionary of size-stocks keyed by Id for a given set of Ids.
    /// Tracked: entities may be mutated (e.g. stock decrement) in the same unit of work.
    /// </summary>
    Task<Dictionary<Guid, ProductVariantSizeStock>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a dictionary of size-stocks keyed by Id for a given set of Ids,
    /// locking matching rows for write update (FOR UPDATE) within the current transaction.
    /// </summary>
    Task<Dictionary<Guid, ProductVariantSizeStock>> GetByIdsForUpdateAsync(List<Guid> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks a size-stock row for hard-removal in the current unit of work.
    /// Size-stocks have no soft-delete column; this is a hard delete.
    /// </summary>
    void Remove(ProductVariantSizeStock sizeStock);
}
