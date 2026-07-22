namespace TagerAI.AI.Providers;

/// <summary>
/// Raised when an agent key has no configured Azure OpenAI deployment.
/// </summary>
public sealed class AzureOpenAiDeploymentNotConfiguredException : InvalidOperationException
{
    public AzureOpenAiDeploymentNotConfiguredException(string agentKey)
        : base($"No Azure OpenAI deployment is configured for agent key '{agentKey}'.")
    {
        AgentKey = agentKey;
    }

    public string AgentKey { get; }
}
