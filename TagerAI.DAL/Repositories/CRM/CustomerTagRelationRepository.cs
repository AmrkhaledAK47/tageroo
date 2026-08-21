using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.CRM
{
    public class CustomerTagRelationRepository : ICustomerTagRelationRepository
    {
        private readonly AppDbContext _context;

        public CustomerTagRelationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerTagRelation>> GetByCustomerIdAsync(
            Guid tenantId, Guid customerId, CancellationToken cancellationToken = default)
        {
            return await _context.CustomerTagRelations
                .Include(r => r.Tag)
                .Where(r => r.TenantId == tenantId && r.CustomerId == customerId)
                .ToListAsync(cancellationToken);
        }

        public async Task<CustomerTag> GetOrCreateTagAsync(
            Guid tenantId, string tagName, CancellationToken cancellationToken = default)
        {
            var normalized = tagName.Trim();

            var existing = await _context.CustomerTags.FirstOrDefaultAsync(
                t => t.TenantId == tenantId && t.DeletedAt == null && t.Name.ToLower() == normalized.ToLower(),
                cancellationToken);

            if (existing is not null)
            {
                return existing;
            }

            var now = DateTimeOffset.UtcNow;
            var newTag = new CustomerTag
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Name = normalized,
                Color = "#9CA3AF", // neutral gray default for AI-created tags — merchant can recolor later
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.CustomerTags.Add(newTag);
            return newTag;
        }

        public async Task AddRelationIfNotExistsAsync(
            Guid tenantId, Guid customerId, Guid tagId, string source, decimal? aiConfidence,
            CancellationToken cancellationToken = default)
        {
            var exists = await _context.CustomerTagRelations.AnyAsync(
                r => r.TenantId == tenantId && r.CustomerId == customerId && r.TagId == tagId,
                cancellationToken);

            if (exists)
            {
                // Never overwrites — a tag already applied (manual or AI) stays as-is.
                return;
            }

            _context.CustomerTagRelations.Add(new CustomerTagRelation
            {
                TenantId = tenantId,
                CustomerId = customerId,
                TagId = tagId,
                Source = source,
                AiConfidence = aiConfidence,
                AppliedAt = DateTimeOffset.UtcNow
            });
        }
    }
}