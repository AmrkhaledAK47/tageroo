namespace TagerAI.Common.Config;

public sealed class DevToolsOptions
{
    public const string SectionName = "DevTools";

    public bool Enabled { get; set; }

    public bool EnableAiTraceSmoke { get; set; }

    public bool DisableBackgroundServices { get; set; }
}
