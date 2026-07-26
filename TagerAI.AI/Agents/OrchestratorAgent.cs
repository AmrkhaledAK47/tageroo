using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using TagerAI.AI.Models.Responses;
using TagerAI.AI.Prompts;
using TagerAI.AI.Models.Enums;

namespace TagerAI.AI.Agents;

public class OrchestratorAgent : IOrchestratorAgent, IChatClient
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

    public async Task<IntentClassificationResult> ClassifyMessageAsync(IEnumerable<ChatMessage> chatMessages, CancellationToken ct = default)
    {
        var systemPrompt = await _promptProvider.GetPromptAsync("orchestrator", ct);

        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, systemPrompt)
        };
        messages.AddRange(chatMessages);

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

    public Task<IntentClassificationResult> ClassifyMessageAsync(string customerMessage, CancellationToken ct = default) =>
        ClassifyMessageAsync(new[] { new ChatMessage(ChatRole.User, customerMessage) }, ct);

    // IChatClient Implementation for DevUI Integration
    public ChatClientMetadata Metadata => new ChatClientMetadata("OrchestratorAgent");

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        CancellationToken cancellationToken = default)
    {
        var result = await ClassifyMessageAsync(chatMessages, cancellationToken);
        
        var jsonResult = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        return new ChatResponse(new ChatMessage(ChatRole.Assistant, jsonResult));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = await GetResponseAsync(chatMessages, options, cancellationToken);
        var text = response.Messages[^1].Text ?? string.Empty;
        yield return new ChatResponseUpdate 
        { 
            Role = ChatRole.Assistant, 
            Contents = new List<AIContent> { new TextContent(text) }
        };
    }

    public void Dispose()
    {
        // Internal _chatClient is managed by DI
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        if (serviceType == typeof(IChatClient))
        {
            return this;
        }
        return null;
    }
}
