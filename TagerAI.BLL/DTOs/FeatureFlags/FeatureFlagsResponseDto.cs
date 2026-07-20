using System.Collections.Generic;

namespace TagerAI.BLL.DTOs.FeatureFlags;

public class FeatureFlagsResponseDto
{
    public Dictionary<string, bool> Flags { get; set; } = new();
}
