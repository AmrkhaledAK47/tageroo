using TagerAI.Common.DTOs.Catalog;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public interface IProductRepository
{
    /// <summary>
    /// Gets a single product row by id within the tenant.
    /// Tracked: the orchestrator may mutate product fields in the same unit of work.
    /// </summary>
    Task<Product?> GetByIdAsync(Guid tenantId, Guid id);

    /// <summary>
    /// Gets a product with its variants (and their size stocks) plus its category loaded.
    /// Tracked: the orchestrator may mutate the returned product (e.g. soft delete) in the same unit of work.
    /// </summary>
    Task<Product?> GetByIdWithVariantsAsync(Guid tenantId, Guid id);

    /// <summary>
    /// Returns a page of products matching the query filters (Status, CategoryId, case-insensitive
    /// Name search). Includes the Category and the FIRST variant (ordered by CreatedAt) only - this
    /// is the lean list query and must NOT eager-load full variant/size trees.
    /// Read-only: query is not tracked. Returns the page items and the total matching count.
    /// </summary>
    Task<(List<Product> Items, int TotalCount)> GetPagedAsync(Guid tenantId, ProductQueryParameters query);

    /// <summary>
    /// Adds a product to the current unit of work. Does not call SaveChangesAsync.
    /// </summary>
    Task AddAsync(Product product);

    /// <summary>
    /// Returns a dictionary of products keyed by Id for a given set of Ids.
    /// Tracked: entities may be mutated in the same unit of work.
    /// </summary>
    Task<Dictionary<Guid, Product>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default);

    Task<List<Product>> GetShareableByIdsAsync(
        Guid tenantId,
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken = default);

    Task<Product?> GetPublicProductAsync(
        string tenantSlug,
        Guid productId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all active products with their active variants and size stocks, ready for
    /// AI extraction context. Read-only: query is not tracked.
    /// Not consumed yet (AI-02 in Sprint 5 will use it) - must simply exist and be correct.
    /// </summary>
    Task<List<Product>> GetActiveCatalogForTenantAsync(Guid tenantId);
}
