namespace TagerAI.Common.Config;

/// <summary>
/// Configuration for the stateless Azure AI Foundry provider.
/// The configured deployments target the GPT-5 mini model, version 2025-08-07.
/// Deployment names remain independently configurable for future per-agent model changes.
/// </summary>
public sealed class AiProviderOptions
{
    public const string SectionName = "AiProvider";

    /// <summary>
    /// Controls whether the authenticated Foundry startup gate is registered.
    /// Test hosts can disable the gate while retaining provider registrations
    /// and options validation.
    /// </summary>
    public bool StartupCheckEnabled { get; set; } = true;

    public string Endpoint { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Maximum duration, in seconds, for an individual Azure OpenAI network operation.
    /// The overall request can include multiple operations and remains cancellable by its caller.
    /// </summary>
    public int NetworkTimeoutSeconds { get; set; } = 300;

    public Dictionary<string, string> DeploymentNames { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
