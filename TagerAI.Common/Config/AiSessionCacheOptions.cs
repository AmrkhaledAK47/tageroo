namespace TagerAI.Common.Config;

public sealed class AiSessionCacheOptions
{
    public const string SectionName = "AiSessionCache";

    public int TimeToLiveMinutes { get; set; } = 15;

    public string KeyPrefix { get; set; } = "tagerai:ai:";
}
