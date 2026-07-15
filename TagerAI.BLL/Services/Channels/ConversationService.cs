using Microsoft.Extensions.Logging;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public class ConversationService : IConversationService
{
    private const int LastMessagePreviewMaxLength = 150;

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ConversationService> _logger;

    public ConversationService(IUnitOfWork unitOfWork, ILogger<ConversationService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Conversation> ResolveAsync(
        Guid tenantId,
        Guid channelId,
        Customer customer,
        IncomingMessageDto dto)
    {
        Conversation? conversation = null;

        if (!string.IsNullOrWhiteSpace(dto.ThreadId))
        {
            conversation = await _unitOfWork.Conversations
                .GetByInstagramThreadIdAsync(tenantId, channelId, dto.ThreadId);
        }

        if (conversation is null)
        {
            conversation = await _unitOfWork.Conversations
                .GetByCustomerAndChannelAsync(tenantId, customer.Id, channelId);
        }

        var preview = TruncatePreview(dto.Content);

        if (conversation is not null)
        {
            await _unitOfWork.Conversations.IncrementUnreadCountAsync(tenantId, conversation.Id);
            await _unitOfWork.Conversations.UpdateLastMessageAsync(tenantId, conversation.Id, preview, dto.Timestamp.UtcDateTime);

            return conversation;
        }

        var now = DateTimeOffset.UtcNow;
        var newConversation = new Conversation
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CustomerId = customer.Id,
            ChannelId = channelId,
            ChannelType = dto.ChannelType,
            InstagramThreadId = dto.ThreadId,
            CustomerName = customer.Name,
            CustomerChannelHandle = dto.SenderExternalId,
            UnreadCount = 1,
            LastMessagePreview = preview,
            LastMessageAt = dto.Timestamp,
            Status = ConversationStatuses.Open,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Conversations.CreateAsync(newConversation);

        _logger.LogInformation(
            "New conversation created for tenant {TenantId}, customer {CustomerId}",
            tenantId,
            customer.Id);

        return newConversation;
    }

    private static string TruncatePreview(string content)
    {
        return content.Length <= LastMessagePreviewMaxLength
            ? content
            : content[..LastMessagePreviewMaxLength];
    }
}
