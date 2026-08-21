using System.Collections.Generic;

namespace TagerAI.Common.Config;

public sealed class GuardrailOptions
{
    public const string SectionName = "Guardrails";

    /// <summary>
    /// Configurable list of blacklisted phrases or regex patterns.
    /// Responses matching any pattern are flagged or blocked by the deterministic GuardrailService.
    /// </summary>
    public List<string> BlacklistedPhrases { get; set; } = new()
    {
        @"\bfree\s+shipping\b",
        @"\bguarantee(d)?\b",
        @"\b100%\s+free\b",
        @"\bdiscount\s+[5-9][0-9]%\b"
    };

    /// <summary>
    /// Minimum confidence threshold required to pass the complete order extraction gate and customer reply gate.
    /// Default is 0.85.
    /// </summary>
    public double MinConfidenceThreshold { get; set; } = 0.85;
}
