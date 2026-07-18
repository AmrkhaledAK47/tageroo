using System;
using System.Threading.Tasks;

namespace TagerAI.BLL.Services.FeatureFlags;

public class AllowAllFeatureFlagAccessPolicy : IFeatureFlagAccessPolicy
{
    public Task<bool> CanMerchantToggleAsync(Guid tenantId, string featureKey)
    {
        return Task.FromResult(true);
    }
}
