using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.BLL.Orchestrators;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.API.DevTools;

/// <summary>
/// A mock agent specifically for Dev UI testing. It intercepts Dev UI chat messages,
/// saves them to the database as if they came from Instagram, and routes them through the 
/// actual AiMessageOrchestrator to simulate the real production inbox flow.
/// </summary>
public class MockInboxAgent : IChatClient
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MockInboxAgent> _logger;

    // DevUI Fallback from Constants
    private static readonly Guid DevTenantId = TagerAI.Common.Config.DevUiTestingConstants.TenantId;
    private static readonly Guid DevConversationId = TagerAI.Common.Config.DevUiTestingConstants.ConversationId;
    private static readonly Guid DevCustomerId = TagerAI.Common.Config.DevUiTestingConstants.CustomerId;

    public MockInboxAgent(IServiceProvider serviceProvider, ILogger<MockInboxAgent> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public ChatClientMetadata Metadata => new ChatClientMetadata("MockInboxAgent");

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        CancellationToken cancellationToken = default)
    {
        var lastMsg = chatMessages.LastOrDefault(m => m.Role == ChatRole.User)?.Text;
        
        if (string.IsNullOrWhiteSpace(lastMsg))
        {
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, "Error: No user message found."));
        }

        using var scope = _serviceProvider.CreateScope();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var orchestrator = scope.ServiceProvider.GetRequiredService<IAiMessageOrchestrator>();
        var tenantAccessor = scope.ServiceProvider.GetRequiredService<TagerAI.Common.Tenancy.ICurrentTenantAccessor>();

        using var tenantScope = tenantAccessor.UseTenant(DevTenantId);

        // 0. Ensure Customer, Channel and Conversation exist for this session
        var existingConv = await uow.Conversations.GetByIdAsync(DevTenantId, DevConversationId, cancellationToken);
        if (existingConv == null)
        {
            // Create a brand new dummy channel on every run
            var newChannelId = Guid.NewGuid();
            var channel = new Channel
            {
                Id = newChannelId,
                TenantId = DevTenantId,
                Type = "instagram",
                ExternalAccountId = $"dev_instagram_{newChannelId}",
                DisplayName = "Dev Instagram",
                AccessToken = "dummy_token",
                Status = "connected",
                CreatedBy = Guid.Parse("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            await uow.Channels.CreateAsync(channel);

            var customer = new Customer
            {
                Id = DevCustomerId,
                TenantId = DevTenantId,
                Name = "Dev Tester",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            await uow.Customers.CreateAsync(customer);

            var customerChannel = new CustomerChannel
            {
                Id = Guid.NewGuid(),
                TenantId = DevTenantId,
                CustomerId = DevCustomerId,
                ChannelType = channel.Type,
                ExternalChannelId = $"dev_customer_ig_{DevCustomerId}",
                Username = "dev_tester_ig",
                CreatedAt = DateTimeOffset.UtcNow
            };
            await uow.CustomerChannels.CreateAsync(customerChannel);

            var conversation = new Conversation
            {
                Id = DevConversationId,
                TenantId = DevTenantId,
                CustomerId = DevCustomerId,
                ChannelId = channel.Id,
                ChannelType = channel.Type,
                CustomerName = "Dev Tester",
                CustomerChannelHandle = $"dev_customer_ig_{DevCustomerId}",
                Status = "open",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            await uow.Conversations.CreateAsync(conversation);
            await uow.SaveChangesAsync(cancellationToken);
        }

        // 1. Mock incoming message
        var messageId = Guid.NewGuid();
        var incomingMsg = new Message
        {
            Id = messageId,
            TenantId = DevTenantId,
            ConversationId = DevConversationId,
            SenderType = "customer",
            SenderId = null, // Must be null for customer messages to avoid fk_messages_users_sender_id violation
            Content = lastMsg,
            CreatedAt = DateTimeOffset.UtcNow,
            DeliveryStatus = "delivered",
            ContentType = "text",
            ChannelMessageId = $"mock_devui_{messageId}"
        };

        await uow.Messages.CreateAsync(incomingMsg);
        await uow.SaveChangesAsync(cancellationToken);

        // 2. Run real sticky-routing pipeline
        try
        {
            await orchestrator.HandleIncomingMessageAsync(DevTenantId, DevConversationId, messageId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MockInboxAgent: AiMessageOrchestrator threw an exception.");
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, $"Pipeline Error: {ex.Message}"));
        }

        // 3. Find the response that was just sent out by checking DB
        // Fetch last 10 messages, look for the newest one from an AI or agent
        var result = await uow.Messages.GetByConversationBeforeAsync(DevTenantId, DevConversationId, null, null, 10, cancellationToken);
        var recentMessages = result.Items;
        
        var outboundMsg = recentMessages
            .Where(m => (m.SenderType == "ai" || m.SenderType == "agent") && m.CreatedAt >= incomingMsg.CreatedAt)
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefault();

        if (outboundMsg != null)
        {
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, outboundMsg.Content));
        }

        // 4. If no message sent, it might be a silent draft update. Show draft state.
        var draft = await uow.OrderDrafts.GetByConversationIdAsync(DevConversationId, DevTenantId, cancellationToken);
        if (draft != null)
        {
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, 
                $"[Silent Mode] No outbound message sent. Draft state updated: {draft.AiMeta}"));
        }

        return new ChatResponse(new ChatMessage(ChatRole.Assistant, 
            "[Silent Mode] Orchestrator completed without sending a reply or updating a draft."));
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

    public void Dispose() { }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        if (serviceType == typeof(IChatClient)) return this;
        return null;
    }
}
