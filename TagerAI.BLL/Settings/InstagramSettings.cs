namespace TagerAI.BLL.Settings;

public class InstagramSettings
{
    public const string SectionName = "Instagram";

    public string AppId { get; set; } = null!;

    public string AppSecret { get; set; } = null!;

    public string GraphApiBaseUrl { get; set; } = null!;

    public string AuthorizationUrl { get; set; } = "https://www.instagram.com/oauth/authorize";

    public string TokenUrl { get; set; } = "https://api.instagram.com/oauth/access_token";

    public string LongLivedTokenUrl { get; set; } = "https://graph.instagram.com/access_token";

    public string CallbackUrl { get; set; } = null!;

    public string FrontendCompletionUrl { get; set; } = null!;

    public string[] Scopes { get; set; } = ["instagram_business_basic", "instagram_business_manage_messages"];

    public string[] SubscribedWebhookFields { get; set; } = ["messages", "messaging_seen"];

    public string WebhookVerifyToken { get; set; } = null!;

    public string TokenEncryptionKey { get; set; } = null!;

    public int OAuthStateLifetimeMinutes { get; set; } = 10;
}
