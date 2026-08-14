using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using TagerAI.AI.Models.Responses;
using TagerAI.AI.Prompts;
using TagerAI.AI.Tools;

namespace TagerAI.AI.Agents;

public class MerchantTasksAgent : IMerchantTasksAgent, IChatClient
{
    private readonly IChatClient _chatClient;
    private readonly IPromptProvider _promptProvider;
    private readonly GetCustomerHistoryTool _getCustomerHistoryTool;
    private readonly GetConversationMessagesTool _getConversationMessagesTool; // ⭐ new
    private readonly ILogger<MerchantTasksAgent> _logger;

    public MerchantTasksAgent(
        [FromKeyedServices("merchant-tasks-agent")] IChatClient chatClient,
        IPromptProvider promptProvider,
        GetCustomerHistoryTool getCustomerHistoryTool,
        GetConversationMessagesTool getConversationMessagesTool, // ⭐ new
        ILogger<MerchantTasksAgent> logger)
    {
        _chatClient = chatClient;
        _promptProvider = promptProvider;
        _getCustomerHistoryTool = getCustomerHistoryTool;
        _getConversationMessagesTool = getConversationMessagesTool; // ⭐ new
        _logger = logger;
    }

    public async Task<MerchantTasksResult> AnalyzeCustomerAsync(
        Guid customerId, Guid? conversationId = null, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "MerchantTasksAgent started analyzing CustomerId: {CustomerId}, ConversationId: {ConversationId}",
            customerId, conversationId);

        try
        {
            var systemPrompt = await _promptProvider.GetPromptAsync("merchant-tasks-agent", ct);

            var userMessageText = conversationId.HasValue
                ? $"Analyze customer {customerId}, conversation {conversationId.Value}. Respond only with valid JSON matching the schema described in the system prompt."
                : $"Analyze customer {customerId}. No conversation is available — use order history only. Respond only with valid JSON matching the schema described in the system prompt.";

            var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, systemPrompt),
                new ChatMessage(ChatRole.User, userMessageText)
            };

            var historyTool = AIFunctionFactory.Create(
                _getCustomerHistoryTool.GetCustomerHistoryAsync,
                "get_customer_history",
                "Reads the customer's order history and existing behavioral tags. Read-only.");

            var tools = new List<AITool> { historyTool };

            // Only offer the conversation-messages tool when we actually have a conversation to read —
            // keeps the agent from calling it with a bogus ID when there isn't one.
            if (conversationId.HasValue)
            {
                var messagesTool = AIFunctionFactory.Create(
                    _getConversationMessagesTool.GetCustomerMessagesAsync,
                    "get_conversation_messages",
                    "Reads the customer's own chat messages in this conversation. Read-only.");
                tools.Add(messagesTool);
            }

            var options = new ChatOptions
            {
                ResponseFormat = ChatResponseFormat.Json,
                Tools = tools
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
                        else if (call.Name == "get_conversation_messages" && conversationId.HasValue)
                        {
                            var convIdArg = call.Arguments != null && call.Arguments.TryGetValue("conversationId", out var convObj)
                                ? Guid.Parse(convObj?.ToString() ?? conversationId.Value.ToString())
                                : conversationId.Value;

                            var toolResult = await _getConversationMessagesTool.GetCustomerMessagesAsync(convIdArg, ct);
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

    public ChatClientMetadata Metadata => new ChatClientMetadata("MerchantTasksAgent");

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("MerchantTasksAgent expects a customerId via AnalyzeCustomerAsync, not raw chat messages.");

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> chatMessages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose() { }
}