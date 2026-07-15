using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Catalog;

public interface ICategoryRepository
{
    /// <summary>
    /// Gets a single category by its identifier within the specified tenant.
    /// Tracked: the orchestrator may mutate or delete the returned entity in the same unit of work.
    /// </summary>
    Task<Category?> GetByIdAsync(Guid tenantId, Guid id);

    /// <summary>
    /// Gets all categories for the tenant along with a computed count of their active products.
    /// Read-only: query is not tracked.
    /// </summary>
    Task<List<Category>> GetAllWithProductCountAsync(Guid tenantId);

    /// <summary>
    /// Checks whether a category name already exists within the tenant, optionally excluding
    /// a specific category id (used on update). Respects the UNIQUE(tenant_id, name) constraint
    /// with a friendly orchestrator-level error instead of a raw DB exception.
    /// </summary>
    Task<bool> NameExistsAsync(Guid tenantId, string name, Guid? excludeId = null);

    /// <summary>
    /// Adds a category to the current unit of work. Does not call SaveChangesAsync.
    /// </summary>
    Task AddAsync(Category category);

    /// <summary>
    /// Counts the products referencing the category within the tenant.
    /// Used by the orchestrator to decide nullify-then-delete semantics.
    /// </summary>
    Task<int> CountReferencingProductsAsync(Guid tenantId, Guid categoryId);

    /// <summary>
    /// Bulk-sets CategoryId = null on all products referencing this category within the tenant.
    /// Per the ExecuteUpdateAsync lesson: fetches tracked products and mutates each in a loop.
    /// Called by the orchestrator BEFORE removing the category itself, inside the same transaction.
    /// </summary>
    Task NullifyCategoryOnProductsAsync(Guid tenantId, Guid categoryId);

    /// <summary>
    /// Marks a category for hard-removal in the current unit of work.
    /// Categories have no soft-delete column; this is a hard delete.
    /// </summary>
    void Remove(Category category);
}
