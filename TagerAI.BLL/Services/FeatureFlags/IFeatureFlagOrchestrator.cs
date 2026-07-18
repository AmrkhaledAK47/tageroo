using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.FeatureFlags;

public interface IFeatureFlagOrchestrator
{
    Task<Dictionary<string, bool>> GetFlagsForTenantAsync(Guid tenantId);
    Task<bool> IsEnabledAsync(Guid tenantId, string featureKey);
    Task SeedDefaultsAsync(Guid tenantId);
    Task<GeneralResult<bool>> ToggleAsync(Guid tenantId, string featureKey, bool isEnabled);
}
