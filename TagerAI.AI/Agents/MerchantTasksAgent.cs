using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TagerAI.AI.Models.Responses;
using TagerAI.AI.Prompts;
using TagerAI.AI.Tools;

namespace TagerAI.AI.Agents
{
    public class MerchantTasksAgent : IMerchantTasksAgent, IChatClient
    {
        private readonly IChatClient _chatClient;
        private readonly IPromptProvider _promptProvider;
        private readonly GetCustomerHistoryTool _getCustomerHistoryTool;
        private readonly ILogger<MerchantTasksAgent> _logger;

        public MerchantTasksAgent(
            [FromKeyedServices("merchant-tasks-agent")] IChatClient chatClient,
            IPromptProvider promptProvider,
            GetCustomerHistoryTool getCustomerHistoryTool,
            ILogger<MerchantTasksAgent> logger)
        {
            _chatClient = chatClient;
            _promptProvider = promptProvider;
            _getCustomerHistoryTool = getCustomerHistoryTool;
            _logger = logger;
        }

        public async Task<MerchantTasksResult> AnalyzeCustomerAsync(Guid customerId, CancellationToken ct = default)
        {
            _logger.LogInformation("MerchantTasksAgent started analyzing CustomerId: {CustomerId}", customerId);

            try
            {
                var systemPrompt = await _promptProvider.GetPromptAsync("merchant-tasks-agent", ct);

                var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, systemPrompt),
                new ChatMessage(ChatRole.User, $"Analyze customer {customerId}. Respond only with valid JSON matching the schema described in the system prompt.")
           
            };

                var tool = AIFunctionFactory.Create(
                    _getCustomerHistoryTool.GetCustomerHistoryAsync,
                    "get_customer_history",
                    "Reads the customer's order history and existing behavioral tags. Read-only.");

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

                    var functionCalls = (lastMsg.Contents ?? new List<AIContent>())
                        .OfType<FunctionCallContent>()
                        .ToList();

                    if (functionCalls.Count > 0)
                    {
                        var resultContents = new List<AIContent>();
                        foreach (var call in functionCalls)
                        {
                            if (call.Name == "get_customer_history")
                            {
                                var customerIdArg = call.Arguments != null && call.Arguments.TryGetValue("customerId", out var idObj)
                                    ? Guid.Parse(idObj?.ToString() ?? customerId.ToString())
                                    : customerId;

                                var toolResult = await _getCustomerHistoryTool.GetCustomerHistoryAsync(customerIdArg, ct);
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
                        var result = JsonSerializer.Deserialize<MerchantTasksResult>(
                            text, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                        return result ?? new MerchantTasksResult();
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "Failed to parse MerchantTasksAgent result for CustomerId: {CustomerId}", customerId);
                        return new MerchantTasksResult();
                    }
                }

                return new MerchantTasksResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during MerchantTasksAgent analysis for CustomerId: {CustomerId}", customerId);
                return new MerchantTasksResult();
            }
        }

        // IChatClient boilerplate — kept only so this agent can also be wired into DevUI later, same as OrderAgent.
        public ChatClientMetadata Metadata => new ChatClientMetadata("MerchantTasksAgent");

        public async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> chatMessages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // DevUI convenience path — not used by AiInsightsOrchestrator, which calls AnalyzeCustomerAsync directly.
            throw new NotSupportedException("MerchantTasksAgent expects a customerId via AnalyzeCustomerAsync, not raw chat messages.");
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> chatMessages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose() { }
    } 
}
