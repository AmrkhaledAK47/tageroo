using TagerAI.AI.Providers;
using TagerAI.Common.Config;

namespace TagerAI.AI.Tests;

public sealed class AiProviderOptionsValidatorTests
{
    private readonly AiProviderOptionsValidator _validator = new();

    [Theory]
    [InlineData(29)]
    [InlineData(901)]
    public void Validate_rejects_unsafe_network_timeout_values(int timeoutSeconds)
    {
        var options = new AiProviderOptions
        {
            StartupCheckEnabled = false,
            NetworkTimeoutSeconds = timeoutSeconds
        };

        var result = _validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains(
            result.Failures,
            failure => failure.Contains("NetworkTimeoutSeconds", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(30)]
    [InlineData(300)]
    [InlineData(900)]
    public void Validate_accepts_supported_network_timeout_values(int timeoutSeconds)
    {
        var options = new AiProviderOptions
        {
            StartupCheckEnabled = false,
            NetworkTimeoutSeconds = timeoutSeconds
        };

        var result = _validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }
}
