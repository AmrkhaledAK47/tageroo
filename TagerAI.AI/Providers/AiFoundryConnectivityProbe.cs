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
        await _chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "Reply with OK.")],
            new ChatOptions { MaxOutputTokens = 10 },
            cancellationToken);
    }
}
