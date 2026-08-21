using Microsoft.Extensions.Options;
using TagerAI.Common.Config;

namespace TagerAI.AI.Providers;

/// <summary>
/// Validates AI provider configuration before the application starts accepting traffic.
/// </summary>
public sealed class AiProviderOptionsValidator : IValidateOptions<AiProviderOptions>
{
    private static readonly string[] RequiredDeploymentNames =
    [
        "orchestrator",
        "order-agent",
        "customer-reply-agent",
        "merchant-tasks-agent",
        "memory-agent",
        "embedding"
    ];

    public ValidateOptionsResult Validate(string? name, AiProviderOptions options)
    {
        var errors = new List<string>();

        if (options.NetworkTimeoutSeconds is < 30 or > 900)
        {
            errors.Add("NetworkTimeoutSeconds must be between 30 and 900 seconds.");
        }

        // Validation remains registered in every host. Test hosts do not need
        // external credentials when the startup gate is explicitly disabled.
        if (!options.StartupCheckEnabled)
        {
            return errors.Count == 0
                ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail(errors);
        }

        if (string.IsNullOrWhiteSpace(options.Endpoint))
        {
            errors.Add("Endpoint is required.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            errors.Add("ApiKey is required.");
        }

        foreach (var agentName in RequiredDeploymentNames)
        {
            if (options.DeploymentNames is null ||
                !options.DeploymentNames.TryGetValue(agentName, out var deploymentName) ||
                string.IsNullOrWhiteSpace(deploymentName))
            {
                errors.Add($"DeploymentNames:{agentName} is required.");
            }
        }

        return errors.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors);
    }
}
