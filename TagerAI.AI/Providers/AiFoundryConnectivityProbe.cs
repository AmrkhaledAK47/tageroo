using Microsoft.Extensions.AI;

namespace TagerAI.AI.Providers;

/// <summary>
/// Performs a minimal authenticated request against the configured Foundry deployment.
/// </summary>
public sealed class AiFoundryConnectivityProbe
{
    private readonly IChatClient _chatClient;

    public AiFoundryConnectivityProbe(IChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task CheckAsync(CancellationToken cancellationToken)
    {
        // Enforce a strict 5-second timeout for the startup probe
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(TimeSpan.FromSeconds(5));

        // Use the smallest possible prompt and strictly limit tokens to minimize latency/cost
        await _chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "Reply with OK.")],
            new ChatOptions { MaxOutputTokens = 10 },
            cts.Token);
    }
}
