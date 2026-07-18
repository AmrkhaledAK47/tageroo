using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.FeatureFlags;

public class FeatureFlagRepository : IFeatureFlagRepository
{
    private readonly AppDbContext _context;

    public FeatureFlagRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TenantFeature>> GetByTenantAsync(Guid tenantId)
    {
        return await _context.Set<TenantFeature>()
            .AsNoTracking()
            .Where(tf => tf.TenantId == tenantId)
            .OrderBy(tf => tf.FeatureKey)
            .ToListAsync();
    }

    public async Task<TenantFeature?> GetByTenantAndKeyAsync(Guid tenantId, string featureKey)
    {
        return await _context.Set<TenantFeature>()
            .AsNoTracking()
            .FirstOrDefaultAsync(tf => tf.TenantId == tenantId && tf.FeatureKey == featureKey);
    }

    public async Task UpsertAsync(Guid tenantId, string featureKey, bool isEnabled, string? metadata = null)
    {
        var existing = await _context.Set<TenantFeature>()
            .FirstOrDefaultAsync(tf => tf.TenantId == tenantId && tf.FeatureKey == featureKey);

        if (existing != null)
        {
            existing.IsEnabled = isEnabled;
            if (metadata != null)
            {
                existing.Metadata = metadata;
            }
            existing.UpdatedAt = DateTimeOffset.UtcNow;
        }
        else
        {
            var newFeature = new TenantFeature
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                FeatureKey = featureKey,
                IsEnabled = isEnabled,
                Metadata = metadata,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            await _context.Set<TenantFeature>().AddAsync(newFeature);
        }
    }

    public async Task AddAsync(TenantFeature feature)
    {
        await _context.Set<TenantFeature>().AddAsync(feature);
    }
}
