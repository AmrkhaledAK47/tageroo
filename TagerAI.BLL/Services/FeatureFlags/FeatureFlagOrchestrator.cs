using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.FeatureFlags;

public class FeatureFlagOrchestrator : IFeatureFlagOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFeatureFlagAccessPolicy _accessPolicy;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<FeatureFlagOrchestrator> _logger;

    public FeatureFlagOrchestrator(
        IUnitOfWork unitOfWork,
        IFeatureFlagAccessPolicy accessPolicy,
        IMemoryCache memoryCache,
        ILogger<FeatureFlagOrchestrator> logger)
    {
        _unitOfWork = unitOfWork;
        _accessPolicy = accessPolicy;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<Dictionary<string, bool>> GetFlagsForTenantAsync(Guid tenantId)
    {
        var cacheKey = $"features:{tenantId}";
        if (_memoryCache.TryGetValue(cacheKey, out Dictionary<string, bool>? cachedFlags) && cachedFlags != null)
        {
            return cachedFlags;
        }

        var dbFeatures = await _unitOfWork.FeatureFlags.GetByTenantAsync(tenantId);
        
        var mergedFlags = new Dictionary<string, bool>(FeatureFlagDefaults.DefaultFlagValues);
        
        foreach (var feature in dbFeatures)
        {
            mergedFlags[feature.FeatureKey] = feature.IsEnabled;
        }

        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
        };
        _memoryCache.Set(cacheKey, mergedFlags, cacheOptions);

        return mergedFlags;
    }

    public async Task<bool> IsEnabledAsync(Guid tenantId, string featureKey)
    {
        var flags = await GetFlagsForTenantAsync(tenantId);
        return flags.TryGetValue(featureKey, out var isEnabled) && isEnabled;
    }

    public async Task SeedDefaultsAsync(Guid tenantId)
    {
        try
        {
            foreach (var kvp in FeatureFlagDefaults.DefaultFlagValues)
            {
                await _unitOfWork.FeatureFlags.UpsertAsync(tenantId, kvp.Key, kvp.Value);
            }
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to seed default feature flags for tenant {TenantId}", tenantId);
        }
    }

    public async Task<GeneralResult<bool>> ToggleAsync(Guid tenantId, string featureKey, bool isEnabled)
    {
        var canToggle = await _accessPolicy.CanMerchantToggleAsync(tenantId, featureKey);
        if (!canToggle)
        {
            return GeneralResult<bool>.Fail(Errors.Unauthorized("You do not have access to toggle this feature.", "AccessDenied"));
        }

        if (isEnabled && FeatureFlagDefaults.FlagDependencies.TryGetValue(featureKey, out var requiredFeatureKey))
        {
            var isPrerequisiteEnabled = await IsEnabledAsync(tenantId, requiredFeatureKey);
            if (!isPrerequisiteEnabled)
            {
                return GeneralResult<bool>.Fail(Errors.Failure($"Prerequisite feature '{requiredFeatureKey}' is not enabled.", ErrorCodes.Feature.FeatureDependencyNotMet));
            }
        }

        await _unitOfWork.FeatureFlags.UpsertAsync(tenantId, featureKey, isEnabled);
        await _unitOfWork.SaveChangesAsync();

        _memoryCache.Remove($"features:{tenantId}");

        return GeneralResult<bool>.Ok(true);
    }
}
