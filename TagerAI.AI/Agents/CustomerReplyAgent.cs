using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using TagerAI.AI.Models.Responses;
using TagerAI.AI.Prompts;
using TagerAI.AI.Tools;

namespace TagerAI.AI.Agents;

public class CustomerReplyAgent : ICustomerReplyAgent, IChatClient
{
    private readonly IChatClient _chatClient;
    private readonly IPromptProvider _promptProvider;
    private readonly SearchActiveProductsTool _searchActiveProductsTool;
    private readonly ILogger<CustomerReplyAgent> _logger;

    public CustomerReplyAgent(
        [FromKeyedServices("customer-reply-agent")] IChatClient chatClient,
        IPromptProvider promptProvider,
        SearchActiveProductsTool searchActiveProductsTool,
        ILogger<CustomerReplyAgent> logger)
    {
        _chatClient = chatClient;
        _promptProvider = promptProvider;
        _searchActiveProductsTool = searchActiveProductsTool;
        _logger = logger;
    }

    public async Task<CustomerReplyResult> GenerateReplyAsync(IEnumerable<ChatMessage> messageHistory, CancellationToken ct = default)
    {
        _logger.LogInformation("CustomerReplyAgent started generating reply from history.");

        try
        {
            var systemPrompt = await _promptProvider.GetPromptAsync("customer-reply-agent", ct);

            var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, systemPrompt)
            };
            messages.AddRange(messageHistory);

            var tool = AIFunctionFactory.Create(_searchActiveProductsTool.SearchActiveProductsAsync, "search_active_products", "Searches active products in the catalog.");

            var options = new ChatOptions
            {
                ResponseFormat = ChatResponseFormat.Json,
                Tools = new List<AITool> { tool }
            };

            while (true)
            {
                var response = await _chatClient.GetResponseAsync(messages, options, cancellationToken: ct);
                
                var lastMsg = response.Messages != null && response.Messages.Count > 0 ? response.Messages[^1] : null;
                if (lastMsg == null)
                {
                    break;
                }

                messages.Add(lastMsg);

                var functionCalls = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OfType<FunctionCallContent>(lastMsg.Contents ?? new List<AIContent>()));
                
                if (functionCalls.Count > 0)
                {
                    var resultContents = new List<AIContent>();
                    foreach (var call in functionCalls)
                    {
                        if (call.Name == "search_active_products")
                        {
                            var queryArg = call.Arguments != null && call.Arguments.TryGetValue("query", out var queryObj) 
                                ? (queryObj?.ToString() ?? string.Empty) 
                                : string.Empty;

                            var sizeArg = call.Arguments != null && call.Arguments.TryGetValue("size", out var sizeObj) 
                                ? sizeObj?.ToString() 
                                : null;

                            var colorArg = call.Arguments != null && call.Arguments.TryGetValue("color", out var colorObj) 
                                ? colorObj?.ToString() 
                                : null;

                            var toolResult = await _searchActiveProductsTool.SearchActiveProductsAsync(queryArg, sizeArg, colorArg, ct);
                            resultContents.Add(new FunctionResultContent(call.CallId, toolResult));
                        }
                    }

                    if (resultContents.Count > 0)
                    {
                        messages.Add(new ChatMessage(ChatRole.Tool, resultContents));
                        continue;
                    }
                }

                var text = lastMsg.Text ?? string.Empty;
                try 
                {
                    var replyResult = JsonSerializer.Deserialize<CustomerReplyResult>(text);
                    return replyResult ?? new CustomerReplyResult();
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to parse customer reply result.");
                    return new CustomerReplyResult { Text = text };
                }
            }

            return new CustomerReplyResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during customer reply generation.");
            return new CustomerReplyResult();
        }
    }

    // IChatClient Implementation for DevUI Integration
    public ChatClientMetadata Metadata => new ChatClientMetadata("CustomerReplyAgent");

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        CancellationToken cancellationToken = default)
    {
        var result = await GenerateReplyAsync(chatMessages, cancellationToken);
        
        var jsonResult = JsonSerializer.Serialize(result, new JsonSerializerOptions 
        { 
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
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
