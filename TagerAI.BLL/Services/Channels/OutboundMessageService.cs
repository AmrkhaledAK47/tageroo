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
    private readonly ILogger<OutboundMessageService> _logger;

    public OutboundMessageService(
        IUnitOfWork unitOfWork,
        IChannelProviderFactory factory,
        ILogger<OutboundMessageService> logger)
    {
        _unitOfWork = unitOfWork;
        _factory = factory;
        _logger = logger;
    }

    public async Task<SendMessageResponse> SendAsync(
        Guid tenantId,
        Guid conversationId,
        string content,
        Guid agentId,
        CancellationToken cancellationToken = default)
    {
        var conversation = await _unitOfWork.Conversations
            .GetByIdAsync(tenantId, conversationId);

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

        var now = DateTimeOffset.UtcNow;
        var message = new Message
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ConversationId = conversationId,
            SenderType = MessageSenderTypes.Agent,
            SenderId = agentId,
            Content = content,
            ContentType = MessageContentTypes.Text,
            AiGenerated = false,
            DeliveryStatus = MessageDeliveryStatuses.Pending,
            CreatedAt = now
        };

        await _unitOfWork.Messages.CreateAsync(message);

        var provider = _factory.GetProvider(channel.Type);

        // TODO: decrypt token via ITokenEncryptionService (not yet implemented).
        var result = await provider.SendMessageAsync(
            channel.ExternalAccountId,
            conversation.CustomerChannelHandle,
            content,
            channel.AccessToken);

        var finalStatus = result.Success
            ? MessageDeliveryStatuses.Sent
            : MessageDeliveryStatuses.Failed;

        await _unitOfWork.Messages.UpdateDeliveryStatusAsync(tenantId, message.Id, finalStatus);
        await _unitOfWork.Conversations.UpdateLastMessageAsync(
            tenantId,
            conversationId,
            content,
            now.UtcDateTime);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (result.Success)
        {
            _logger.LogInformation(
                "Message sent. ConversationId: {ConversationId}, MessageId: {MessageId}",
                conversationId,
                message.Id);
        }
        else
        {
            _logger.LogWarning(
                "Message send failed. ConversationId: {ConversationId}, Error: {Error}",
                conversationId,
                result.ErrorMessage);
        }

        return new SendMessageResponse
        {
            MessageId = message.Id,
            DeliveryStatus = finalStatus,
            Success = result.Success,
            ErrorMessage = result.ErrorMessage
        };
    }
}
