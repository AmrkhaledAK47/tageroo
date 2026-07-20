using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.FeatureFlags;

public interface IFeatureFlagRepository
{
    Task<List<TenantFeature>> GetByTenantAsync(Guid tenantId);
    Task<TenantFeature?> GetByTenantAndKeyAsync(Guid tenantId, string featureKey);
    Task UpsertAsync(Guid tenantId, string featureKey, bool isEnabled, string? metadata = null);
    Task AddAsync(TenantFeature feature);
}
