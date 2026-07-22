using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models;
namespace TagerAI.DAL.Data.SeedData;

public static class TenantFeatureSeed
{
    private static readonly string[] Keys =
    [
        FeatureKeys.AiReplySuggestions,
        FeatureKeys.AiOrderExtraction,
        FeatureKeys.AiAutoSend,
        FeatureKeys.AiProfileBuilding,
        FeatureKeys.AiAutoTagging,
        FeatureKeys.KanbanBoard,
        FeatureKeys.CsvExport
    ];

    public static readonly TenantFeature[] Data = Build();

    private static TenantFeature[] Build()
    {
        var rows = new List<TenantFeature>();
        foreach (var tenant in new[] { "tenant-a", "tenant-b", "tenant-c" })
        {
            foreach (var key in Keys)
            {
                bool enabled;

                if (key is FeatureKeys.AiOrderExtraction or FeatureKeys.AiReplySuggestions)
                {
                    enabled = tenant is "tenant-a" or "tenant-b";
                }
                else if (key == FeatureKeys.AiAutoSend)
                {
                    enabled = false;
                }
                else
                {
                    enabled = tenant == "tenant-a" || (tenant == "tenant-b" && key is FeatureKeys.KanbanBoard or FeatureKeys.CsvExport);
                }

                rows.Add(new TenantFeature
                {
                    Id = SeedIds.Id($"{tenant}-{key}"),
                    TenantId = SeedIds.Id(tenant),
                    FeatureKey = key,
                    IsEnabled = enabled,
                    Metadata = key == FeatureKeys.AiReplySuggestions ? "{\"monthly_token_budget\":500000,\"min_confidence\":0.75}" : null,
                    UpdatedAt = SeedIds.UpdatedAt
                });
            }
        }

        return rows.ToArray();
    }
}
