using Microsoft.Extensions.Logging;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public class MessageService : IMessageService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<MessageService> _logger;

    public MessageService(IUnitOfWork unitOfWork, ILogger<MessageService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Message?> PersistAsync(
        Guid tenantId,
        Guid conversationId,
        IncomingMessageDto dto)
    {
        var exists = await _unitOfWork.Messages
            .ExistsByChannelMessageIdAsync(tenantId, conversationId, dto.ChannelMessageId);

        if (exists)
        {
            _logger.LogWarning(
                "Duplicate message detected, skipping. ChannelMessageId: {ChannelMessageId}",
                dto.ChannelMessageId);

            return null;
        }

        var message = new Message
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ConversationId = conversationId,
            ChannelMessageId = dto.ChannelMessageId,
            SenderType = MessageSenderTypes.Customer,
            SenderId = null,
            Content = dto.Content,
            ContentType = dto.ContentType,
            AiGenerated = false,
            DeliveryStatus = MessageDeliveryStatuses.Delivered,
            CreatedAt = dto.Timestamp
        };

        await _unitOfWork.Messages.CreateAsync(message);

        return message;
    }
}
