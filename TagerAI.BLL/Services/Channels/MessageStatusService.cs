using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public sealed class MessageStatusService : IMessageStatusService
{
    private static readonly Dictionary<string, int> StatusOrder = new(StringComparer.Ordinal)
    {
        [MessageDeliveryStatuses.Pending] = 0,
        [MessageDeliveryStatuses.Sent] = 1,
        [MessageDeliveryStatuses.Delivered] = 2,
        [MessageDeliveryStatuses.Read] = 3,
        [MessageDeliveryStatuses.Failed] = 4
    };

    private readonly IUnitOfWork _unitOfWork;
    private readonly IInboxHubService _hubService;

    public MessageStatusService(IUnitOfWork unitOfWork, IInboxHubService hubService)
    {
        _unitOfWork = unitOfWork;
        _hubService = hubService;
    }

    public async Task<Guid?> ApplyAsync(Guid tenantId, Guid channelId, MessageStatusUpdateDto update, CancellationToken cancellationToken = default)
    {
        var messages = new List<Message>();
        var changedDispatches = new List<MessageDispatch>();
        var usedWatermarkFallback = false;
        foreach (var externalId in update.ChannelMessageIds.Distinct(StringComparer.Ordinal))
        {
            var dispatch = await _unitOfWork.Messages.GetDispatchByProviderMessageIdAsync(
                tenantId,
                channelId,
                externalId,
                cancellationToken);
            if (dispatch is not null)
            {
                if (ShouldAdvance(dispatch.Status, update.DeliveryStatus))
                {
                    dispatch.Status = update.DeliveryStatus;
                    dispatch.Message.DeliveryStatus = OutboundMessageService.AggregateStatus(dispatch.Message.Dispatches);
                    changedDispatches.Add(dispatch);
                }

                messages.Add(dispatch.Message);
                continue;
            }

            var message = await _unitOfWork.Messages.GetByChannelMessageIdAsync(
                tenantId,
                channelId,
                externalId,
                cancellationToken);
            if (message is not null) messages.Add(message);
        }

        if (messages.Count == 0 && !string.IsNullOrWhiteSpace(update.SenderExternalId))
        {
            var customerChannel = await _unitOfWork.CustomerChannels.GetByExternalChannelIdAsync(tenantId, "instagram", update.SenderExternalId);
            if (customerChannel is not null)
            {
                var conversation = await _unitOfWork.Conversations.GetByCustomerAndChannelAsync(tenantId, customerChannel.CustomerId, channelId);
                if (conversation is not null)
                {
                    messages = await _unitOfWork.Messages.GetAgentMessagesBeforeAsync(tenantId, conversation.Id, update.Timestamp, cancellationToken);
                    usedWatermarkFallback = true;
                }
            }
        }

        if (usedWatermarkFallback)
        {
            foreach (var message in messages.Where(message => message.Dispatches.Count > 0))
            {
                foreach (var dispatch in message.Dispatches.Where(dispatch =>
                             ShouldAdvance(dispatch.Status, update.DeliveryStatus)))
                {
                    dispatch.Status = update.DeliveryStatus;
                    changedDispatches.Add(dispatch);
                }

                message.DeliveryStatus = OutboundMessageService.AggregateStatus(message.Dispatches);
            }
        }

        foreach (var message in messages
                     .DistinctBy(message => message.Id)
                     .Where(message => message.Dispatches.Count == 0 && ShouldAdvance(message.DeliveryStatus, update.DeliveryStatus)))
        {
            message.DeliveryStatus = update.DeliveryStatus;
        }

        if (messages.Count == 0) return null;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var dispatch in changedDispatches.DistinctBy(dispatch => dispatch.Id))
        {
            await _hubService.SendMessageStatusChangedAsync(tenantId, new MessageStatusChangedDto
            {
                MessageId = dispatch.Message.Id,
                ConversationId = dispatch.Message.ConversationId,
                ChannelId = channelId,
                DeliveryStatus = dispatch.Message.DeliveryStatus,
                DeliveryPartId = dispatch.Id,
                DeliveryPartKind = dispatch.Kind,
                DeliveryPartStatus = dispatch.Status,
                ChangedAt = DateTimeOffset.UtcNow
            }, cancellationToken);
        }

        foreach (var message in messages
                     .DistinctBy(message => message.Id)
                     .Where(message => changedDispatches.All(dispatch => dispatch.MessageId != message.Id)))
        {
            await _hubService.SendMessageStatusChangedAsync(tenantId, new MessageStatusChangedDto
            {
                MessageId = message.Id,
                ConversationId = message.ConversationId,
                ChannelId = channelId,
                DeliveryStatus = message.DeliveryStatus,
                ChangedAt = DateTimeOffset.UtcNow
            }, cancellationToken);
        }

        return messages[0].ConversationId;
    }

    private static bool ShouldAdvance(string current, string next)
    {
        if (next == MessageDeliveryStatuses.Failed) return current == MessageDeliveryStatuses.Pending;
        return StatusOrder.GetValueOrDefault(next) > StatusOrder.GetValueOrDefault(current);
    }
}
