namespace TagerAI.Common.Config;

public sealed class AiToolsOptions
{
    public const string SectionName = "AiTools";

    /// <summary>
    /// Dev-only flag to allow falling back to a seeded tenant when no tenant context exists.
    /// Defaults to <c>false</c> (safe for production). Enable only via appsettings.Development.json.
    /// MUST remain false in all non-development environments.
    /// </summary>
    public bool AllowDevTenantFallback { get; set; } = false;
}
