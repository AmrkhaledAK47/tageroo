namespace TagerAI.Common.Config;

/// <summary>
/// Configuration for the stateless Azure AI Foundry provider.
/// The configured deployments target the GPT-5 mini model, version 2025-08-07.
/// Deployment names remain independently configurable for future per-agent model changes.
/// </summary>
public sealed class AiProviderOptions
{
    public const string SectionName = "AiProvider";

    public string Endpoint { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;

    public Dictionary<string, string> DeploymentNames { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
