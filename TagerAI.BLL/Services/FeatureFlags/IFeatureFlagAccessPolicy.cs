using System;
using System.Threading.Tasks;

namespace TagerAI.BLL.Services.FeatureFlags;

public interface IFeatureFlagAccessPolicy
{
    Task<bool> CanMerchantToggleAsync(Guid tenantId, string featureKey);
}
