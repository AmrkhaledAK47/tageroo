using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using TagerAI.Common.Config;

namespace TagerAI.AI.Providers;

/// <summary>
/// Creates stateless Microsoft.Extensions.AI chat clients for configured Azure OpenAI deployments.
/// </summary>
public sealed class AzureOpenAiProviderFactory
{
    private readonly AiProviderOptions _options;

    public AzureOpenAiProviderFactory(IOptions<AiProviderOptions> options)
    {
        _options = options.Value;
    }

    /// <summary>
    /// Creates a chat-completions client for the deployment configured for <paramref name="agentKey"/>.
    /// </summary>
    /// <exception cref="AzureOpenAiDeploymentNotConfiguredException">
    /// Thrown when <paramref name="agentKey"/> has no configured deployment.
    /// </exception>
    public IChatClient CreateClient(string agentKey)
    {
        if (string.IsNullOrWhiteSpace(agentKey) ||
            _options.DeploymentNames is null ||
            !_options.DeploymentNames.TryGetValue(agentKey, out var deploymentName) ||
            string.IsNullOrWhiteSpace(deploymentName))
        {
            throw new AzureOpenAiDeploymentNotConfiguredException(agentKey);
        }

        // Azure.AI.OpenAI supplies the single retry layer for this client through
        // its ClientModel pipeline. Do not add an IChatClient retry decorator here.
        var azureClient = new AzureOpenAIClient(
            new Uri(_options.Endpoint),
            new AzureKeyCredential(_options.ApiKey),
            new AzureOpenAIClientOptions());

        return azureClient
            .GetChatClient(deploymentName)
            .AsIChatClient();
    }
}
