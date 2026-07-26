namespace TagerAI.Common.Config;

public sealed class AiToolsOptions
{
    public const string SectionName = "AiTools";

    /// <summary>
    /// Dev-only flag to allow falling back to a seeded tenant when no tenant context exists.
    /// Default is false. MUST be false in production environments.
    /// </summary>
    public bool AllowDevTenantFallback { get; set; } = true;
}
