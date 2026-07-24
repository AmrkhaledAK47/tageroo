using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using TagerAI.AI.Models.Responses;
using TagerAI.AI.Prompts;
using TagerAI.AI.Models.Enums;

namespace TagerAI.AI.Agents;

public class OrchestratorAgent : IOrchestratorAgent
{
    private readonly IChatClient _chatClient;
    private readonly IPromptProvider _promptProvider;
    private readonly ILogger<OrchestratorAgent> _logger;

    public OrchestratorAgent(
        [FromKeyedServices("orchestrator")] IChatClient chatClient,
        IPromptProvider promptProvider,
        ILogger<OrchestratorAgent> logger)
    {
        _chatClient = chatClient;
        _promptProvider = promptProvider;
        _logger = logger;
    }

    public async Task<IntentClassificationResult> ClassifyMessageAsync(string customerMessage, CancellationToken ct = default)
    {
        var systemPrompt = await _promptProvider.GetPromptAsync("orchestrator", ct);

        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, systemPrompt),
            new ChatMessage(ChatRole.User, customerMessage)
        };

        var options = new ChatOptions
        {
            ResponseFormat = ChatResponseFormat.Json
        };

        var response = await _chatClient.GetResponseAsync(messages, options, cancellationToken: ct);
        
        try 
        {
            var text = response.ToString(); 
            var result = JsonSerializer.Deserialize<IntentClassificationResult>(text);
            return result ?? new IntentClassificationResult { Intent = AiIntents.Unclear };
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse intent classification result: {RawOutput}", response.ToString());
            return new IntentClassificationResult { Intent = AiIntents.Unclear };
        }
    }
}
