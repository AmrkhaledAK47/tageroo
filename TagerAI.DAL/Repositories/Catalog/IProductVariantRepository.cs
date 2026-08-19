using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public interface IProductVariantRepository
{
    /// <summary>
    /// Gets a single variant with its size stocks loaded.
    /// Tracked: the orchestrator may mutate the returned variant in the same unit of work.
    /// </summary>
    Task<ProductVariant?> GetByIdAsync(Guid tenantId, Guid id);

    /// <summary>
    /// Gets a single variant with its parent product and category loaded.
    /// Read-only (AsNoTracking) for embedding generation.
    /// </summary>
    Task<ProductVariant?> GetByIdWithProductAndCategoryAsync(Guid tenantId, Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets all variants for a product within the tenant.
    /// Read-only: query is not tracked.
    /// </summary>
    Task<List<ProductVariant>> GetByProductIdAsync(Guid tenantId, Guid productId);

    /// <summary>
    /// Adds a variant to the current unit of work. Does not call SaveChangesAsync.
    /// </summary>
    Task AddAsync(ProductVariant variant);

    /// <summary>
    /// Returns a dictionary of variants keyed by Id for a given set of Ids.
    /// Tracked: entities may be mutated in the same unit of work.
    /// </summary>
    Task<Dictionary<Guid, ProductVariant>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deletes a single variant by fetching the tracked entity and setting DeletedAt = now.
    /// Per the ExecuteUpdateAsync lesson: never bulk-update; mutate the tracked entity directly.
    /// Does not call SaveChangesAsync.
    /// </summary>
    Task SoftDeleteAsync(Guid tenantId, Guid id);

    /// <summary>
    /// Soft-deletes every variant belonging to a product by fetching all tracked variants and
    /// setting DeletedAt on each in a loop (tracked mutation, not ExecuteUpdateAsync).
    /// Called by the orchestrator when soft-deleting a product, inside the same transaction.
    /// Does not call SaveChangesAsync.
    /// </summary>
    Task SoftDeleteAllForProductAsync(Guid tenantId, Guid productId);

    /// <summary>
    /// Loads the full product graph (parent Product, Category, and SizeStocks) for multiple ProductVariant IDs in a single query.
    /// </summary>
    Task<List<ProductVariant>> GetVariantsWithProductGraphAsync(Guid tenantId, List<Guid> variantIds, CancellationToken ct = default);

    /// <summary>
    /// Gets all variants (including inactive/draft) for products within the tenant.
    /// Excludes soft-deleted variants automatically via EF Core query filters.
    /// </summary>
    Task<List<ProductVariant>> GetAllVariantsWithProductGraphAsync(Guid tenantId, CancellationToken ct = default);
}
