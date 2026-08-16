using Hangfire;
using Microsoft.Extensions.Logging;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Jobs.AiMessageProcessingJob;
using TagerAI.BLL.Orchestrators;
using TagerAI.BLL.Services.Channels.Exceptions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public class WebhookOrchestrator : IWebhookOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICustomerResolver _customerResolver;
    private readonly IConversationService _conversationService;
    private readonly IMessageService _messageService;
    private readonly IInboxHubService _inboxHubService;
    private readonly ILogger<WebhookOrchestrator> _logger;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;
    private readonly IAiMessageOrchestrator _aiMessageOrchestrator;
    private readonly IBackgroundJobClient _backgroundJobClient;
    public WebhookOrchestrator(
        IUnitOfWork unitOfWork,
        ICustomerResolver customerResolver,
        IConversationService conversationService,
        IMessageService messageService,
        IInboxHubService inboxHubService,
        ICurrentTenantAccessor currentTenantAccessor,
        IAiMessageOrchestrator aiMessageOrchestrator,
        ILogger<WebhookOrchestrator> logger,
        IBackgroundJobClient backgroundJobClient)
    {
        _unitOfWork = unitOfWork;
        _customerResolver = customerResolver;
        _conversationService = conversationService;
        _messageService = messageService;
        _inboxHubService = inboxHubService;
        _currentTenantAccessor = currentTenantAccessor;
        _aiMessageOrchestrator = aiMessageOrchestrator;
        _backgroundJobClient = backgroundJobClient;
        _logger = logger;
    }

    public async Task<bool> HandleIncomingMessageAsync(
        Guid tenantId,
        IncomingMessageDto dto,
        CancellationToken cancellationToken = default)
    {

        using var tenantScope = _currentTenantAccessor.UseTenant(tenantId);
        var channel = await _unitOfWork.Channels
            .GetByExternalAccountAsync(tenantId, dto.ChannelType, dto.ExternalAccountId);

        if (channel is null)
        {
            throw new ChannelNotFoundException(tenantId, dto.ChannelType, dto.ExternalAccountId);
        }

        var customer = await _customerResolver.ResolveAsync(tenantId, dto);
        var conversation = await _conversationService.ResolveAsync(tenantId, channel.Id, customer, dto);
        var message = await _messageService.PersistAsync(tenantId, conversation.Id, dto);

        if (message is null)
        {
            return false;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Webhook processed: tenant {TenantId}, conversation {ConversationId}, message {MessageId}",
            tenantId,
            conversation.Id,
            message.Id);

        try
        {
            var counts = await _unitOfWork.Conversations.GetUnreadCountsAsync(
                tenantId,
                channel.Id,
                cancellationToken);
            await _inboxHubService.SendReceiveMessageAsync(tenantId, new ReceiveMessageEventDto
            {
                Message = InboxMapper.ToMessage(message),
                Conversation = InboxMapper.ToSummary(conversation, channel),
                TotalUnreadCount = counts.TotalUnreadCount,
                ChannelUnreadCount = counts.ChannelUnreadCount
            }, cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                exception,
                "Failed to push inbox notification for tenant {TenantId}, conversation {ConversationId}, message {MessageId}",
                tenantId,
                conversation.Id,
                message.Id);
        }
        try
        {
            _backgroundJobClient.Enqueue<IAiMessageProcessingJob>(job =>
                job.ProcessAsync(tenantId, conversation.Id, message.Id, CancellationToken.None));

            _logger.LogInformation(
                "AI message processing job enqueued: tenant {TenantId}, conversation {ConversationId}, message {MessageId}",
                tenantId,
                conversation.Id,
                message.Id);
        }
        catch (Exception exception)
        {
          
            _logger.LogError(
                exception,
                "Failed to enqueue AI message processing job for tenant {TenantId}, conversation {ConversationId}, message {MessageId}",
                tenantId,
                conversation.Id,
                message.Id);
        }

        return true;
    }


      
}
