using Microsoft.Extensions.Logging;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Exceptions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public class OutboundMessageService : IOutboundMessageService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IChannelProviderFactory _factory;
    private readonly IChannelTokenProtector _tokenProtector;
    private readonly IInboxHubService _hubService;
    private readonly ILogger<OutboundMessageService> _logger;

    public OutboundMessageService(
        IUnitOfWork unitOfWork,
        IChannelProviderFactory factory,
        IChannelTokenProtector tokenProtector,
        IInboxHubService hubService,
        ILogger<OutboundMessageService> logger)
    {
        _unitOfWork = unitOfWork;
        _factory = factory;
        _tokenProtector = tokenProtector;
        _hubService = hubService;
        _logger = logger;
    }

    public async Task<SendMessageResponse> SendAsync(
        Guid tenantId,
        Guid conversationId,
        string content,
        Guid agentId,
        Guid clientMessageId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _unitOfWork.Messages.GetByClientMessageIdAsync(tenantId, clientMessageId, cancellationToken);
        if (existing is not null)
        {
            return ToResponse(existing, existing.DeliveryStatus != MessageDeliveryStatuses.Failed);
        }

        var conversation = await _unitOfWork.Conversations
            .GetByIdAsync(tenantId, conversationId, cancellationToken);

        if (conversation is null)
        {
            throw new NotFoundException($"Conversation {conversationId} not found for tenant {tenantId}");
        }

        var channel = await _unitOfWork.Channels
            .GetByIdAsync(tenantId, conversation.ChannelId);

        if (channel is null)
        {
            throw new NotFoundException($"Channel {conversation.ChannelId} not found");
        }

        if (string.IsNullOrWhiteSpace(conversation.CustomerChannelHandle))
        {
            throw new NotFoundException($"Conversation {conversationId} has no customer channel handle'ExternalCustomerId'");
        }

        var recipientExternalId = conversation.CustomerChannelHandle;
        var now = DateTimeOffset.UtcNow;
        var message = new Message
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ConversationId = conversationId,
            ClientMessageId = clientMessageId,
            SenderType = MessageSenderTypes.Agent,
            SenderId = agentId,
            Content = content,
            ContentType = MessageContentTypes.Text,
            AiGenerated = false,
            DeliveryStatus = MessageDeliveryStatuses.Pending,
            CreatedAt = now
        };

        await _unitOfWork.Messages.CreateAsync(message);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await DeliverAsync(tenantId, conversation, channel, message, recipientExternalId, cancellationToken);
    }

    public async Task<SendMessageResponse> RetryAsync(Guid tenantId, Guid messageId, Guid agentId, CancellationToken cancellationToken = default)
    {
        var message = await _unitOfWork.Messages.GetByIdAsync(tenantId, messageId, cancellationToken);
        if (message is null || message.SenderType != MessageSenderTypes.Agent)
        {
            throw new NotFoundException($"Message {messageId} was not found.");
        }

        if (message.DeliveryStatus != MessageDeliveryStatuses.Failed)
        {
            return ToResponse(message, true);
        }

        var conversation = await _unitOfWork.Conversations.GetByIdAsync(tenantId, message.ConversationId, cancellationToken)
            ?? throw new NotFoundException($"Conversation {message.ConversationId} was not found.");
        var channel = await _unitOfWork.Channels.GetByIdAsync(tenantId, conversation.ChannelId)
            ?? throw new NotFoundException($"Channel {conversation.ChannelId} was not found.");
        var recipientExternalId = conversation.CustomerChannelHandle
            ?? throw new NotFoundException($"Conversation {conversation.Id} has no customer channel handle.");
        message.SenderId ??= agentId;
        message.DeliveryStatus = MessageDeliveryStatuses.Pending;
        message.LastError = null;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await DeliverAsync(tenantId, conversation, channel, message, recipientExternalId, cancellationToken);
    }

    private async Task<SendMessageResponse> DeliverAsync(
        Guid tenantId,
        Conversation conversation,
        Channel channel,
        Message message,
        string recipientExternalId,
        CancellationToken cancellationToken)
    {
        if (channel.Status != ChannelStatuses.Connected || !_tokenProtector.IsProtected(channel.AccessToken))
        {
            channel.Status = ChannelStatuses.Expired;
            message.DeliveryStatus = MessageDeliveryStatuses.Failed;
            message.LastError = "The Instagram channel must be reconnected.";
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _hubService.SendChannelStatusChangedAsync(tenantId, new ChannelStatusChangedDto { ChannelId = channel.Id, Status = channel.Status }, cancellationToken);
            return ToResponse(message, false);
        }

        var provider = _factory.GetProvider(channel.Type);
        var accessToken = _tokenProtector.Unprotect(channel.AccessToken);
        var result = await provider.SendMessageAsync(
            channel.ExternalAccountId,
            recipientExternalId,
            message.Content,
            accessToken,
            cancellationToken);

        var finalStatus = result.Success
            ? MessageDeliveryStatuses.Sent
            : MessageDeliveryStatuses.Failed;

        await _unitOfWork.Messages.UpdateDeliveryStatusAsync(tenantId, message.Id, finalStatus);
        message.ChannelMessageId = result.ExternalMessageId;
        message.LastError = result.Success ? null : result.ErrorMessage;
        await _unitOfWork.Conversations.UpdateLastMessageAsync(
            tenantId,
            conversation.Id,
            message.Content,
            message.CreatedAt.UtcDateTime,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (result.Success)
        {
            _logger.LogInformation(
                "Message sent. ConversationId: {ConversationId}, MessageId: {MessageId}",
                conversation.Id,
                message.Id);
        }
        else
        {
            _logger.LogWarning(
                "Message send failed. ConversationId: {ConversationId}, Error: {Error}",
                conversation.Id,
                result.ErrorMessage);
        }

        var counts = await _unitOfWork.Conversations.GetUnreadCountsAsync(
            tenantId,
            channel.Id,
            cancellationToken);
        await _hubService.SendReceiveMessageAsync(tenantId, new ReceiveMessageEventDto
        {
            Message = InboxMapper.ToMessage(message),
            Conversation = InboxMapper.ToSummary(conversation, channel),
            TotalUnreadCount = counts.TotalUnreadCount,
            ChannelUnreadCount = counts.ChannelUnreadCount
        }, cancellationToken);
        await _hubService.SendMessageStatusChangedAsync(tenantId, new MessageStatusChangedDto
        {
            MessageId = message.Id,
            ConversationId = conversation.Id,
            ChannelId = channel.Id,
            DeliveryStatus = finalStatus,
            ChangedAt = DateTimeOffset.UtcNow
        }, cancellationToken);

        return ToResponse(message, result.Success);
    }

    private static SendMessageResponse ToResponse(Message message, bool success) => new()
        {
            MessageId = message.Id,
            ClientMessageId = message.ClientMessageId,
            DeliveryStatus = message.DeliveryStatus,
            Success = success,
            ErrorMessage = message.LastError
        };
}
