using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.CRM
{
    public interface ICustomerTagRelationRepository
    {
        Task<List<CustomerTagRelation>> GetByCustomerIdAsync(
            Guid tenantId, Guid customerId, CancellationToken cancellationToken = default);

        // Finds an existing tag by name (case-insensitive) within the tenant, or creates it
        // if it doesn't exist yet. Needed because MerchantTasksAgent returns tag *names*, not IDs.
        Task<CustomerTag> GetOrCreateTagAsync(
            Guid tenantId, string tagName, CancellationToken cancellationToken = default);

        // Adds a CustomerTagRelation row only if one doesn't already exist for this
        // (customer, tag) pair — regardless of source. Never overwrites a manually-applied tag.
        Task AddRelationIfNotExistsAsync(
            Guid tenantId, Guid customerId, Guid tagId, string source, decimal? aiConfidence,
            CancellationToken cancellationToken = default);
    }
}
