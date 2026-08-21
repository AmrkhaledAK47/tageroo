namespace TagerAI.Common.Config;

public sealed class AiSessionCacheOptions
{
    public const string SectionName = "AiSessionCache";

    /// <summary>
    /// Redis TTL for an AI session snapshot. Defaults to 1440 minutes (24 h).
    /// This is a deliberate locked decision: Redis key expiry IS the "new vs. stale conversation"
    /// rule — both a brand-new conversation and one whose key has expired hit the same cold-start
    /// path in the session provider. Do not add a separate manual staleness check.
    /// Valid range: 1 – 1440 (enforced by DI validation at startup).
    /// </summary>
    public int TimeToLiveMinutes { get; set; } = 1440;

    public string KeyPrefix { get; set; } = "tagerai:ai:";
}
