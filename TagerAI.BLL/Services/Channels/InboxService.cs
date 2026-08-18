using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public sealed class InboxService : IInboxService
{
    private const int MaximumPageSize = 100;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInboxHubService _hubService;

    public InboxService(IUnitOfWork unitOfWork, IInboxHubService hubService)
    {
        _unitOfWork = unitOfWork;
        _hubService = hubService;
    }

    public async Task<GeneralResult<PaginatedList<ConversationSummaryDto>>> GetConversationsAsync(Guid tenantId, Guid? channelId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        if (!await IsValidChannelFilterAsync(tenantId, channelId, cancellationToken))
        {
            return GeneralResult<PaginatedList<ConversationSummaryDto>>.Fail(
                Errors.NotFound("Channel was not found.", "ChannelNotFound"));
        }

        pageNumber = Math.Max(pageNumber, 1);
        pageSize = Math.Clamp(pageSize, 1, MaximumPageSize);
        var (items, totalCount) = await _unitOfWork.Conversations.GetInboxAsync(tenantId, channelId, pageNumber, pageSize, cancellationToken);
        return GeneralResult<PaginatedList<ConversationSummaryDto>>.Ok(
            new PaginatedList<ConversationSummaryDto>(
                items.Select(conversation => InboxMapper.ToSummary(conversation, conversation.Channel)).ToList(),
                totalCount,
                pageNumber,
                pageSize));
    }


    public async Task<GeneralResult<UnreadCountDto>> GetUnreadCountAsync(Guid tenantId, Guid? channelId, CancellationToken cancellationToken = default)
    {
        if (!await IsValidChannelFilterAsync(tenantId, channelId, cancellationToken))
        {
            return GeneralResult<UnreadCountDto>.Fail(
                Errors.NotFound("Channel was not found.", "ChannelNotFound"));
        }

        var counts = await _unitOfWork.Conversations.GetUnreadCountsAsync(tenantId, channelId, cancellationToken);
        return GeneralResult<UnreadCountDto>.Ok(new UnreadCountDto
        {
            TotalUnreadCount = counts.TotalUnreadCount,
            ChannelId = channelId,
            ChannelUnreadCount = counts.ChannelUnreadCount
        });
    }

    public async Task<GeneralResult<ConversationDetailsDto>> GetConversationAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var conversation = await _unitOfWork.Conversations.GetDetailsAsync(tenantId, conversationId, cancellationToken);
        if (conversation is null)
        {
            return GeneralResult<ConversationDetailsDto>.Fail(Errors.NotFound("Conversation was not found.", "ConversationNotFound"));
        }

        return GeneralResult<ConversationDetailsDto>.Ok(new ConversationDetailsDto
        {
            Id = conversation.Id,
            CustomerId = conversation.CustomerId,
            CustomerName = string.IsNullOrWhiteSpace(conversation.CustomerName)
                ? conversation.Customer.Channels
                    .FirstOrDefault(channel => channel.ChannelType == conversation.ChannelType &&
                        channel.ExternalChannelId == conversation.CustomerChannelHandle)
                    ?.Username ?? conversation.CustomerChannelHandle
                : conversation.CustomerName,
            CustomerHandle = conversation.CustomerChannelHandle,
            CustomerProfilePictureUrl = conversation.Customer.Channels
                .FirstOrDefault(channel => channel.ChannelType == conversation.ChannelType &&
                    channel.ExternalChannelId == conversation.CustomerChannelHandle)
                ?.ProfilePictureUrl,
            CustomerLastActiveAt = conversation.Customer.LastActiveAt,
            ChannelId = conversation.ChannelId,
            ChannelType = conversation.ChannelType,
            ChannelDisplayName = InboxMapper.EffectiveDisplayName(conversation.Channel),
            ChannelExternalAccountId = conversation.Channel.ExternalAccountId,
            ChannelStatus = conversation.Channel.Status,
            UnreadCount = conversation.UnreadCount,
            Status = conversation.Status,
            AssignedTo = conversation.AssignedTo,
            CreatedAt = conversation.CreatedAt
        });
    }

    public async Task<GeneralResult<CursorPage<MessageDto>>> GetMessagesAsync(Guid tenantId, Guid conversationId, string? before, int pageSize, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Conversations.GetByIdAsync(tenantId, conversationId, cancellationToken) is null)
        {
            return GeneralResult<CursorPage<MessageDto>>.Fail(Errors.NotFound("Conversation was not found.", "ConversationNotFound"));
        }

        if (!TryDecodeCursor(before, out var beforeCreatedAt, out var beforeId))
        {
            return GeneralResult<CursorPage<MessageDto>>.Fail(Errors.Validation("The message cursor is invalid.", "InvalidCursor"));
        }

        pageSize = Math.Clamp(pageSize, 1, MaximumPageSize);
        var (messages, hasMore) = await _unitOfWork.Messages.GetByConversationBeforeAsync(
            tenantId, conversationId, beforeCreatedAt, beforeId, pageSize, cancellationToken);

        var oldest = messages.FirstOrDefault();
        return GeneralResult<CursorPage<MessageDto>>.Ok(new CursorPage<MessageDto>
        {
            Items = messages.Select(InboxMapper.ToMessage).ToList(),
            HasMore = hasMore,
            NextCursor = hasMore && oldest is not null ? EncodeCursor(oldest.CreatedAt, oldest.Id) : null
        });
    }

    public async Task<GeneralResult<ConversationReadDto>> MarkReadAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var conversation = await _unitOfWork.Conversations.GetDetailsAsync(tenantId, conversationId, cancellationToken);
        if (conversation is null)
        {
            return GeneralResult<ConversationReadDto>.Fail(Errors.NotFound("Conversation was not found.", "ConversationNotFound"));
        }

        var delivery = new ChannelActionDelivery
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ChannelId = conversation.ChannelId,
            ConversationId = conversation.Id,
            Provider = conversation.Channel.Type,
            ActionType = ChannelActionTypes.MarkSeen,
            RecipientExternalId = conversation.CustomerChannelHandle,
            Status = ChannelActionDeliveryStatuses.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var markedRead = await _unitOfWork.ExecuteInTransactionAsync(async transactionCancellationToken =>
        {
            if (!await _unitOfWork.Conversations.MarkReadAsync(
                    tenantId,
                    conversationId,
                    transactionCancellationToken))
            {
                return false;
            }

            await _unitOfWork.ChannelActionDeliveries.EnqueueIfAbsentAsync(
                delivery,
                transactionCancellationToken);
            return true;
        }, cancellationToken);

        if (!markedRead)
        {
            return GeneralResult<ConversationReadDto>.Fail(Errors.NotFound("Conversation was not found.", "ConversationNotFound"));
        }

        var counts = await _unitOfWork.Conversations.GetUnreadCountsAsync(
            tenantId,
            conversation.ChannelId,
            cancellationToken);
        var result = new ConversationReadDto
        {
            ConversationId = conversationId,
            ChannelId = conversation.ChannelId,
            TotalUnreadCount = counts.TotalUnreadCount,
            ChannelUnreadCount = counts.ChannelUnreadCount
        };
        await _hubService.SendConversationReadAsync(tenantId, result, cancellationToken);
        return GeneralResult<ConversationReadDto>.Ok(result);
    }

    private async Task<bool> IsValidChannelFilterAsync(
        Guid tenantId,
        Guid? channelId,
        CancellationToken cancellationToken)
    {
        return !channelId.HasValue ||
               await _unitOfWork.Channels.GetByIdAsync(tenantId, channelId.Value, cancellationToken) is not null;
    }

    private static string EncodeCursor(DateTimeOffset createdAt, Guid id)
    {
        var value = $"{createdAt.UtcTicks.ToString(CultureInfo.InvariantCulture)}:{id:D}";
        return WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(value));
    }

    private static bool TryDecodeCursor(string? cursor, out DateTimeOffset? createdAt, out Guid? id)
    {
        createdAt = null;
        id = null;
        if (string.IsNullOrWhiteSpace(cursor)) return true;

        try
        {
            var value = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(cursor));
            var parts = value.Split(':', 2);
            if (parts.Length != 2 || !long.TryParse(parts[0], CultureInfo.InvariantCulture, out var ticks) || !Guid.TryParse(parts[1], out var parsedId)) return false;
            createdAt = new DateTimeOffset(ticks, TimeSpan.Zero);
            id = parsedId;
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }


    //------------------------------------------------------------------------------------
    public async Task<GeneralResult<PaginatedList<ConversationSummaryDto>>> GetConversationsAsync(
    Guid tenantId,
    Guid? channelId,
    List<Guid>? tagIds,
    int pageNumber,
    int pageSize,
    CancellationToken cancellationToken = default)
    {
        if (!await IsValidChannelFilterAsync(tenantId, channelId, cancellationToken))
        {
            return GeneralResult<PaginatedList<ConversationSummaryDto>>.Fail(
                Errors.NotFound("Channel was not found.", "ChannelNotFound"));
        }

        pageNumber = Math.Max(pageNumber, 1);
        pageSize = Math.Clamp(pageSize, 1, MaximumPageSize);

        var (items, totalCount) = await _unitOfWork.Conversations.GetInboxAsync(
            tenantId, channelId, tagIds, pageNumber, pageSize, cancellationToken);

        return GeneralResult<PaginatedList<ConversationSummaryDto>>.Ok(
            new PaginatedList<ConversationSummaryDto>(
                items.Select(conversation => InboxMapper.ToSummary(conversation, conversation.Channel)).ToList(),
                totalCount,
                pageNumber,
                pageSize));
    }
    //------------------------------------------------------------------------------------


}
