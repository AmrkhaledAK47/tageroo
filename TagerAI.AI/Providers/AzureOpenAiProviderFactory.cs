using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using TagerAI.Common.Config;

using Polly;

namespace TagerAI.AI.Providers;

/// <summary>
/// Creates stateless Microsoft.Extensions.AI chat clients for configured Azure OpenAI deployments.
/// </summary>
public sealed class AzureOpenAiProviderFactory
{
    private readonly AiProviderOptions _options;
    private readonly ResiliencePipeline _pipeline;

    public AzureOpenAiProviderFactory(IOptions<AiProviderOptions> options, ResiliencePipeline pipeline)
    {
        _options = options.Value;
        _pipeline = pipeline;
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

        // Azure.AI.OpenAI supplies the single retry layer and the AI-specific
        // network-operation timeout. The shared wrapper adds a circuit breaker.
        var clientOptions = new AzureOpenAIClientOptions
        {
            NetworkTimeout = TimeSpan.FromSeconds(_options.NetworkTimeoutSeconds)
        };

        var azureClient = new AzureOpenAIClient(
            new Uri(_options.Endpoint),
            new AzureKeyCredential(_options.ApiKey),
            clientOptions);

        var innerClient = azureClient
            .GetChatClient(deploymentName)
            .AsIChatClient();

        return new ResilientChatClient(innerClient, _pipeline)
            .AsBuilder()
            .UseOpenTelemetry(
                sourceName: AiTelemetry.ChatSourceName,
                configure: telemetry => telemetry.EnableSensitiveData = false)
            .Build();
    }

    /// <summary>
    /// Creates an embedding generator for the configured "embedding" deployment.
    /// </summary>
    /// <exception cref="AzureOpenAiDeploymentNotConfiguredException">
    /// Thrown when "embedding" has no configured deployment.
    /// </exception>
    public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator()
    {
        string agentKey = "embedding";
        if (string.IsNullOrWhiteSpace(agentKey) ||
            _options.DeploymentNames is null ||
            !_options.DeploymentNames.TryGetValue(agentKey, out var deploymentName) ||
            string.IsNullOrWhiteSpace(deploymentName))
        {
            throw new AzureOpenAiDeploymentNotConfiguredException(agentKey);
        }

        var clientOptions = new AzureOpenAIClientOptions
        {
            NetworkTimeout = TimeSpan.FromSeconds(_options.NetworkTimeoutSeconds)
        };

        var azureClient = new AzureOpenAIClient(
            new Uri(_options.Endpoint),
            new AzureKeyCredential(_options.ApiKey),
            clientOptions);

        var innerGenerator = azureClient
            .GetEmbeddingClient(deploymentName)
            .AsIEmbeddingGenerator();

        return new ResilientEmbeddingGenerator<string, Embedding<float>>(innerGenerator, _pipeline)
            .AsBuilder()
            .UseOpenTelemetry(
                sourceName: AiTelemetry.ChatSourceName, // Assuming shared telemetry source name or we can use another
                configure: telemetry => telemetry.EnableSensitiveData = false)
            .Build();
    }
}
