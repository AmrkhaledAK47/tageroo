using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models.CRM;

namespace TagerAI.DAL.Repositories.CRM
{
    public interface ICustomerInsightRepository
    {
        Task<List<CustomerInsight>> GetByCustomerIdAsync(
            Guid tenantId, Guid customerId, CancellationToken cancellationToken = default);

        // Upserts a single insight_key for this customer — matches the
        // UNIQUE(tenant_id, customer_id, insight_key) constraint on the table.
        Task UpsertAsync(
            Guid tenantId, Guid customerId, string insightKey, string insightValue,
            decimal? confidence, CancellationToken cancellationToken = default);
    }
}
