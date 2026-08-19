using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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
using TagerAI.AI.Services;
using TagerAI.AI.Caching;
using TagerAI.Common.Config;

namespace TagerAI.AI.Agents;

public class OrderAgent : IOrderAgent, IChatClient
{
    private readonly IChatClient _chatClient;
    private readonly IPromptProvider _promptProvider;
    private readonly SearchActiveProductsTool _searchActiveProductsTool;
    private readonly IOrderDraftPersistenceService _orderDraftPersistenceService;
    private readonly IOptions<DevToolsOptions> _devToolsOptions;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OrderAgent> _logger;

    public OrderAgent(
        [FromKeyedServices("order-agent")] IChatClient chatClient,
        IPromptProvider promptProvider,
        SearchActiveProductsTool searchActiveProductsTool,
        IOrderDraftPersistenceService orderDraftPersistenceService,
        IOptions<DevToolsOptions> devToolsOptions,
        IServiceProvider serviceProvider,
        ILogger<OrderAgent> logger)
    {
        _chatClient = chatClient;
        _promptProvider = promptProvider;
        _searchActiveProductsTool = searchActiveProductsTool;
        _orderDraftPersistenceService = orderDraftPersistenceService;
        _devToolsOptions = devToolsOptions;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<OrderExtractionResult> ExtractOrderAsync(IEnumerable<ChatMessage> messageHistory, CancellationToken ct = default)
    {
        _logger.LogInformation("OrderAgent started extracting order draft from history.");
        _logger.LogInformation("[US2] Purchase conversation started");

        try
        {
            var systemPrompt = await _promptProvider.GetPromptAsync("order-agent", ct);

            TagerAI.DAL.Data.Models.OrderDraft? draft = null;
            if (TagerAiSessionContextProvider.SessionContext.TryGet(out var sessionTenantId, out var sessionConvId, out _))
            {
                using var scope = _serviceProvider.CreateScope();
                var uow = scope.ServiceProvider.GetRequiredService<TagerAI.DAL.UnitOfWork.IUnitOfWork>();
                draft = await uow.OrderDrafts.GetByConversationIdAsync(sessionConvId, sessionTenantId, ct).ConfigureAwait(false);
            }

            if (draft != null)
            {
                string? existingPhone = null;
                string? existingAddress = null;
                if (!string.IsNullOrWhiteSpace(draft.AiMeta))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(draft.AiMeta);
                        if (doc.RootElement.TryGetProperty("customerPhone", out var pProp) && pProp.ValueKind == JsonValueKind.String) existingPhone = pProp.GetString();
                        if (doc.RootElement.TryGetProperty("shippingAddress", out var aProp) && aProp.ValueKind == JsonValueKind.String) existingAddress = aProp.GetString();
                    }
                    catch { }
                }

                if (!string.IsNullOrWhiteSpace(draft.Items) && draft.Items != "[]")
                {
                    systemPrompt += $"\n\nCURRENT SHOPPING CART STATE (Single Source of Truth):\nItems:\n{draft.Items}\n\n";
                    if (!string.IsNullOrWhiteSpace(existingPhone) || !string.IsNullOrWhiteSpace(existingAddress))
                    {
                        systemPrompt += $"Gathered Delivery Info:\nPhone: {existingPhone ?? "null"}\nAddress: {existingAddress ?? "null"}\n\n";
                        systemPrompt += "Preserve the Gathered Delivery Info in your JSON output (`customerPhone` and `shippingAddress`). ";
                    }

                    systemPrompt += "You must use this state as the base of all operations. If the customer asks to add, remove, or modify items, apply the change to this list and output the entire updated list in the JSON 'items' array. If they ask to update quantity, size, color of an existing item, or remove it, update the existing item in the list directly without calling search_active_products. ONLY call search_active_products if the customer requests a different product or a completely new variant/size not already listed in the cart.";
                }
            }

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
                    var extractionResult = JsonSerializer.Deserialize<OrderExtractionResult>(text);
                    if (extractionResult != null)
                    {
                        bool anyMatched = false;
                        if (extractionResult.Items != null)
                        {
                            foreach (var item in extractionResult.Items)
                            {
                                if (item.ProductId != null && item.ProductVariantId != null && item.SizeStockId != null)
                                {
                                    anyMatched = true;
                                    break;
                                }
                            }
                        }

                        if (anyMatched)
                        {
                            _logger.LogInformation("[US2] Exact match selected");
                        }
                        else
                        {
                            _logger.LogInformation("[US2] No exact match found");
                            _logger.LogInformation("[US2] Returning similar products");
                        }

                        if (extractionResult.AiMeta?.Items != null)
                        {
                            foreach (var itemMeta in extractionResult.AiMeta.Items)
                            {
                                if (itemMeta.MissingFields != null)
                                {
                                    foreach (var field in itemMeta.MissingFields)
                                    {
                                        _logger.LogInformation("[US2] Missing field: {Field}", field);
                                    }
                                }
                            }
                        }

                        if (extractionResult.Reply?.NextExpectedField != null)
                        {
                            _logger.LogInformation("[US2] Asking customer for {Field}", extractionResult.Reply.NextExpectedField);
                        }

                        // Debug Persistence Flow
                        if (_devToolsOptions.Value.Enabled)
                        {
                            _logger.LogInformation("[US2] Debug persistence enabled");

                            if (!TagerAiSessionContextProvider.SessionContext.TryGet(out var tenantId, out var conversationId, out _))
                            {
                                tenantId = DevUiTestingConstants.TenantId;
                                conversationId = DevUiTestingConstants.ConversationId;

                                using var scope = _serviceProvider.CreateScope();
                                var bootstrapper = scope.ServiceProvider.GetRequiredService<TagerAI.AI.DevTools.IDevContextBootstrapper>();
                                await bootstrapper.EnsureContextExistsAsync(tenantId, conversationId, DevUiTestingConstants.CustomerId, ct).ConfigureAwait(false);
                            }

                            await _orderDraftPersistenceService.PersistOrderDraftAsync(tenantId, conversationId, extractionResult, ct).ConfigureAwait(false);
                        }
                    }
                    return extractionResult ?? new OrderExtractionResult();
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to parse final order extraction result.");
                    throw;
                }
            }

            throw new InvalidOperationException("Failed to extract order: LLM did not return a text response.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during order extraction.");
            throw;
        }
    }

    // IChatClient Implementation for DevUI Integration
    public ChatClientMetadata Metadata => new ChatClientMetadata("OrderAgent");

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        CancellationToken cancellationToken = default)
    {
        var result = await ExtractOrderAsync(chatMessages, cancellationToken);
        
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
