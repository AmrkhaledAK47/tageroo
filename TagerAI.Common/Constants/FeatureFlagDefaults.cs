using System.Collections.Generic;

namespace TagerAI.Common.Constants;

public static class FeatureFlagDefaults
{
    public static readonly IReadOnlyDictionary<string, bool> DefaultFlagValues = new Dictionary<string, bool>
    {
        { FeatureKeys.AiReplySuggestions, false },
        { FeatureKeys.AiOrderExtraction, false },
        { FeatureKeys.AiAutoSend, false },
        { FeatureKeys.AiProfileBuilding, false },
        { FeatureKeys.AiAutoTagging, false },
        { FeatureKeys.AiFollowupAlerts, false },
        { FeatureKeys.AiFaqExtraction, false },
        { FeatureKeys.AiDashboardInsights, false },
        { FeatureKeys.KanbanBoard, true },
        { FeatureKeys.CsvExport, true }
    };

    public static readonly IReadOnlyDictionary<string, string> FlagDependencies = new Dictionary<string, string>
    {
        { FeatureKeys.AiAutoSend, FeatureKeys.AiOrderExtraction }
    };
}
