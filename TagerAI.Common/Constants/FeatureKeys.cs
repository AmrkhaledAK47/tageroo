namespace TagerAI.Common.Constants;

public static class FeatureKeys
{
    public const string AiReplySuggestions = "ai_reply_suggestions";
    public const string AiOrderExtraction = "ai_order_extraction";
    public const string AiAutoSend = "ai_auto_send";
    public const string AiProfileBuilding = "ai_profile_building";
    public const string AiAutoTagging = "ai_auto_tagging";
    public const string AiFollowupAlerts = "ai_followup_alerts";
    public const string AiFaqExtraction = "ai_faq_extraction";
    public const string AiDashboardInsights = "ai_dashboard_insights";
    public const string KanbanBoard = "kanban_board";
    public const string CsvExport = "csv_export";

    public static readonly IReadOnlyCollection<string> All = new[]
    {
        AiReplySuggestions,
        AiOrderExtraction,
        AiAutoSend,
        AiProfileBuilding,
        AiAutoTagging,
        AiFollowupAlerts,
        AiFaqExtraction,
        AiDashboardInsights,
        KanbanBoard,
        CsvExport
    };
}
