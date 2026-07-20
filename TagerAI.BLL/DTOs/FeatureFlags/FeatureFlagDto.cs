namespace TagerAI.BLL.DTOs.FeatureFlags;

public class FeatureFlagDto
{
    public string FeatureKey { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
}
