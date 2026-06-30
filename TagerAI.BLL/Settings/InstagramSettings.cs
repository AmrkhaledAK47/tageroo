namespace TagerAI.BLL.Settings;

public class InstagramSettings
{
    public const string SectionName = "Instagram";

    public string AppId { get; set; } = null!;

    public string AppSecret { get; set; } = null!;

    public string GraphApiBaseUrl { get; set; } = "https://graph.facebook.com/v19.0";

    public string WebhookVerifyToken { get; set; } = null!;
}
