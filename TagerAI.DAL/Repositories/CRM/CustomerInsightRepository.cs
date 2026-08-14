using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models.CRM;
using Microsoft.EntityFrameworkCore;

namespace TagerAI.DAL.Repositories.CRM
{
    public class CustomerInsightRepository : ICustomerInsightRepository
    {
        private readonly AppDbContext _context;

        public CustomerInsightRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<CustomerInsight>> GetByCustomerIdAsync(
            Guid tenantId, Guid customerId, CancellationToken cancellationToken = default)
        {
            return _context.CustomerInsights
                .Where(ci => ci.TenantId == tenantId && ci.CustomerId == customerId)
                .ToListAsync(cancellationToken);
        }

        public async Task UpsertAsync(
            Guid tenantId, Guid customerId, string insightKey, string insightValue,
            decimal? confidence, CancellationToken cancellationToken = default)
        {
            var existing = await _context.CustomerInsights.FirstOrDefaultAsync(
                ci => ci.TenantId == tenantId && ci.CustomerId == customerId && ci.InsightKey == insightKey,
                cancellationToken);

            if (existing is null)
            {
                _context.CustomerInsights.Add(new CustomerInsight
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    CustomerId = customerId,
                    InsightKey = insightKey,
                    InsightValue = insightValue,
                    Confidence = confidence
                });
            }
            else
            {
                existing.InsightValue = insightValue;
                existing.Confidence = confidence;
            }
        }
    }
}