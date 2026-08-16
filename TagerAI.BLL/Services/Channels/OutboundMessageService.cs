using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Exceptions;
using TagerAI.BLL.Infrastructure.Email;
using TagerAI.BLL.Services.Catalog;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public sealed class OutboundMessageService : IOutboundMessageService
{
    private static readonly Dictionary<string, int> StatusOrder = new(StringComparer.Ordinal)
    {
        [MessageDeliveryStatuses.Pending] = 0,
        [MessageDeliveryStatuses.Sent] = 1,
        [MessageDeliveryStatuses.Delivered] = 2,
        [MessageDeliveryStatuses.Read] = 3
    };

    private readonly IUnitOfWork _unitOfWork;
    private readonly IChannelProviderFactory _factory;
    private readonly IChannelTokenProtector _tokenProtector;
    private readonly IInboxHubService _hubService;
    private readonly IProductMessageSnapshotFactory _snapshotFactory;
    private readonly StorefrontSettings _storefront;
    private readonly ILogger<OutboundMessageService> _logger;
    private readonly EmailSettings _settings;

    
    public OutboundMessageService(
        IUnitOfWork unitOfWork,
        IChannelProviderFactory factory,
        IChannelTokenProtector tokenProtector,
        IInboxHubService hubService,
        IProductMessageSnapshotFactory snapshotFactory,
        IOptions<StorefrontSettings> storefrontOptions,
        ILogger<OutboundMessageService> logger, IOptions<EmailSettings> options)
    {
        _unitOfWork = unitOfWork;
        _factory = factory;
        _tokenProtector = tokenProtector;
        _hubService = hubService;
        _snapshotFactory = snapshotFactory;
        _storefront = storefrontOptions.Value;
        _logger = logger;
        _settings = options.Value;

    }

    public async Task<SendMessageResponse> SendAsync(
        Guid tenantId,
        Guid conversationId,
        SendMessageRequest request,
        Guid? agentId,
        string senderType = MessageSenderTypes.Agent,
        CancellationToken cancellationToken = default)
    {
        var existing = await _unitOfWork.Messages.GetByClientMessageIdAsync(
            tenantId,
            request.ClientMessageId,
            cancellationToken);
        if (existing is not null)
        {
            return ToResponse(existing);
        }

        var conversation = await _unitOfWork.Conversations.GetDetailsAsync(
     tenantId,
     conversationId,
     cancellationToken) ?? throw new NotFoundException("Conversation was not found.");
        var channel = await _unitOfWork.Channels.GetByIdAsync(
            tenantId,
            conversation.ChannelId,
            cancellationToken) ?? throw new NotFoundException("Channel was not found.");
        var recipientExternalId = conversation.CustomerChannelHandle
            ?? throw new NotFoundException("The conversation has no customer channel handle.");

        var messageId = Guid.NewGuid();
        var content = request.Content?.Trim() ?? string.Empty;
        var snapshots = await _snapshotFactory.CreateAsync(
            tenantId,
            messageId,
            request.ProductIds,
            cancellationToken);
        var message = new Message
        {
            Id = messageId,
            TenantId = tenantId,
            ConversationId = conversationId,
            ClientMessageId = request.ClientMessageId,
            SenderType = senderType,
            SenderId = agentId,
            Content = content,
            ContentType = ResolveContentType(content, snapshots.Count),
            AiGenerated = senderType == MessageSenderTypes.Ai,
            DeliveryStatus = MessageDeliveryStatuses.Pending,
            CreatedAt = DateTimeOffset.UtcNow,
            ProductAttachments = snapshots.ToList(),
            Dispatches = CreateDispatches(tenantId, messageId, content, snapshots.Count)
        };

        await _unitOfWork.Messages.CreateAsync(message);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await DeliverPendingAsync(
            tenantId,
            conversation,
            channel,
            message,
            recipientExternalId,
            cancellationToken);
        return ToResponse(message);
    }

    public Task<SendMessageResponse> SendAsync(
        Guid tenantId,
        Guid conversationId,
        string content,
        Guid? agentId,
        Guid clientMessageId,
        string senderType = MessageSenderTypes.Agent,
        CancellationToken cancellationToken = default) =>
        SendAsync(
            tenantId,
            conversationId,
            new SendMessageRequest { ClientMessageId = clientMessageId, Content = content },
            agentId,
            senderType,
            cancellationToken);

    public async Task<SendMessageResponse> RetryAsync(
        Guid tenantId,
        Guid messageId,
        Guid? agentId,
        CancellationToken cancellationToken = default)
    {
        var message = await _unitOfWork.Messages.GetByIdAsync(tenantId, messageId, cancellationToken);
        if (message is null || message.SenderType != MessageSenderTypes.Agent)
        {
            throw new NotFoundException("Message was not found.");
        }

        var failed = message.Dispatches
            .Where(dispatch => dispatch.Status == MessageDeliveryStatuses.Failed)
            .ToList();
        if (failed.Count == 0)
        {
            return ToResponse(message);
        }

        var conversation = await _unitOfWork.Conversations.GetDetailsAsync(
    tenantId,
    message.ConversationId,
    cancellationToken) ?? throw new NotFoundException("Conversation was not found.");
        var channel = await _unitOfWork.Channels.GetByIdAsync(
            tenantId,
            conversation.ChannelId,
            cancellationToken) ?? throw new NotFoundException("Channel was not found.");
        var recipientExternalId = conversation.CustomerChannelHandle
            ?? throw new NotFoundException("The conversation has no customer channel handle.");

        message.SenderId ??= agentId;
        foreach (var dispatch in failed)
        {
            dispatch.Status = MessageDeliveryStatuses.Pending;
            dispatch.LastError = null;
        }

        message.DeliveryStatus = AggregateStatus(message.Dispatches);
        message.LastError = null;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await DeliverPendingAsync(
            tenantId,
            conversation,
            channel,
            message,
            recipientExternalId,
            cancellationToken);
        return ToResponse(message);
    }

    private async Task DeliverPendingAsync(
        Guid tenantId,
        Conversation conversation,
        Channel channel,
        Message message,
        string recipientExternalId,
        CancellationToken cancellationToken)
    {
        var pending = message.Dispatches
            .Where(dispatch => dispatch.Status == MessageDeliveryStatuses.Pending)
            .OrderBy(dispatch => dispatch.Kind == MessageDispatchKinds.Text ? 0 : 1)
            .ToList();

        if (channel.Status != ChannelStatuses.Connected || !_tokenProtector.IsProtected(channel.AccessToken))
        {
            foreach (var dispatch in pending)
            {
                dispatch.Status = MessageDeliveryStatuses.Failed;
                dispatch.LastError = "The channel must be reconnected.";
            }

            channel.Status = ChannelStatuses.Expired;
            message.DeliveryStatus = MessageDeliveryStatuses.Failed;
            message.LastError = "The channel must be reconnected.";
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _hubService.SendChannelStatusChangedAsync(
                tenantId,
                new ChannelStatusChangedDto { ChannelId = channel.Id, Status = channel.Status },
                cancellationToken);
            await PublishMessageAsync(tenantId, conversation, channel, message, cancellationToken);
            return;
        }

        var provider = _factory.GetProvider(channel.Type);
        var accessToken = _tokenProtector.Unprotect(channel.AccessToken);

        foreach (var dispatch in pending)
        {
            dispatch.AttemptCount++;
            SendMessageResultDto result;
            try
            {
                result = await provider.SendMessageAsync(
                    channel.ExternalAccountId,
                    BuildPayload(dispatch, message, recipientExternalId),
                    accessToken,
                    cancellationToken);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                _logger.LogWarning(
                    exception,
                    "Provider dispatch failed. ConversationId: {ConversationId}, MessageId: {MessageId}, DispatchKind: {DispatchKind}",
                    conversation.Id,
                    message.Id,
                    dispatch.Kind);
                result = new SendMessageResultDto
                {
                    Success = false,
                    ErrorMessage = "The message provider could not be reached."
                };
            }

            dispatch.Status = result.Success
                ? MessageDeliveryStatuses.Sent
                : MessageDeliveryStatuses.Failed;
            dispatch.ProviderMessageId = result.ExternalMessageId;
            dispatch.LastError = result.Success ? null : SanitizeProviderError(result.ErrorMessage);
            if (dispatch.Kind == MessageDispatchKinds.Text && message.Dispatches.Count == 1)
            {
                message.ChannelMessageId = result.ExternalMessageId;
            }

            message.DeliveryStatus = AggregateStatus(message.Dispatches);
            message.LastError = message.Dispatches.FirstOrDefault(item => item.Status == MessageDeliveryStatuses.Failed)?.LastError;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await PublishStatusAsync(tenantId, conversation, channel, message, dispatch, cancellationToken);
        }

        var preview = !string.IsNullOrWhiteSpace(message.Content)
            ? message.Content
            : BuildProductPreview(message.ProductAttachments);
        await _unitOfWork.Conversations.UpdateLastMessageAsync(
            tenantId,
            conversation.Id,
            preview,
            message.CreatedAt.UtcDateTime,
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await PublishMessageAsync(tenantId, conversation, channel, message, cancellationToken);
    }

    private OutgoingMessageDto BuildPayload(
        MessageDispatch dispatch,
        Message message,
        string recipientExternalId)
    {
        return new OutgoingMessageDto
        {
            RecipientExternalId = recipientExternalId,
            Kind = dispatch.Kind,
            Content = dispatch.Kind == MessageDispatchKinds.Text ? message.Content : null,
            ProductCards = dispatch.Kind == MessageDispatchKinds.ProductCarousel
                ? message.ProductAttachments
                    .OrderBy(item => item.SortOrder)
                    .Select(item => new OutgoingProductCardDto
                    {
                        Title = item.ProductName,
                        Subtitle = $"{item.CurrencyCode} {item.Price:0.00}",
                        ImageUrl = item.ImageUrl,
                        ProductUrl = item.ProductUrl,
                        ButtonTitle = _storefront.ProductButtonTitle
                    })
                    .ToList()
                : []
        };
    }

    private async Task PublishMessageAsync(
        Guid tenantId,
        Conversation conversation,
        Channel channel,
        Message message,
        CancellationToken cancellationToken)
    {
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
    }

    private Task PublishStatusAsync(
        Guid tenantId,
        Conversation conversation,
        Channel channel,
        Message message,
        MessageDispatch dispatch,
        CancellationToken cancellationToken) =>
        _hubService.SendMessageStatusChangedAsync(tenantId, new MessageStatusChangedDto
        {
            MessageId = message.Id,
            ConversationId = conversation.Id,
            ChannelId = channel.Id,
            DeliveryStatus = message.DeliveryStatus,
            DeliveryPartId = dispatch.Id,
            DeliveryPartKind = dispatch.Kind,
            DeliveryPartStatus = dispatch.Status,
            ChangedAt = DateTimeOffset.UtcNow
        }, cancellationToken);

    internal static string AggregateStatus(IEnumerable<MessageDispatch> dispatches)
    {
        var parts = dispatches.ToList();
        if (parts.Count == 0)
        {
            return MessageDeliveryStatuses.Pending;
        }

        if (parts.Any(part => part.Status == MessageDeliveryStatuses.Failed))
        {
            return MessageDeliveryStatuses.Failed;
        }

        return parts
            .OrderBy(part => StatusOrder.GetValueOrDefault(part.Status))
            .First()
            .Status;
    }

    private static List<MessageDispatch> CreateDispatches(
        Guid tenantId,
        Guid messageId,
        string content,
        int productCount)
    {
        var dispatches = new List<MessageDispatch>();
        if (!string.IsNullOrWhiteSpace(content))
        {
            dispatches.Add(CreateDispatch(tenantId, messageId, MessageDispatchKinds.Text));
        }

        if (productCount > 0)
        {
            dispatches.Add(CreateDispatch(tenantId, messageId, MessageDispatchKinds.ProductCarousel));
        }

        return dispatches;
    }

    private static MessageDispatch CreateDispatch(Guid tenantId, Guid messageId, string kind) => new()
    {
        Id = Guid.NewGuid(),
        TenantId = tenantId,
        MessageId = messageId,
        Kind = kind,
        Status = MessageDeliveryStatuses.Pending
    };

    private static string ResolveContentType(string content, int productCount) =>
        (!string.IsNullOrWhiteSpace(content), productCount > 0) switch
        {
            (true, true) => MessageContentTypes.Mixed,
            (false, true) => MessageContentTypes.Product,
            _ => MessageContentTypes.Text
        };

    private static string BuildProductPreview(IEnumerable<MessageProductAttachment> products)
    {
        var ordered = products.OrderBy(item => item.SortOrder).ToList();
        return ordered.Count switch
        {
            0 => "Product",
            1 => ordered[0].ProductName,
            _ => $"{ordered[0].ProductName} +{ordered.Count - 1}"
        };
    }

    private static string SanitizeProviderError(string? error) =>
        string.IsNullOrWhiteSpace(error) || error.TrimStart().StartsWith('{')
            ? "The message provider rejected this delivery."
            : error;

    private static SendMessageResponse ToResponse(Message message) => new()
    {
        MessageId = message.Id,
        ClientMessageId = message.ClientMessageId,
        DeliveryStatus = message.DeliveryStatus,
        Success = message.DeliveryStatus != MessageDeliveryStatuses.Failed,
        ErrorMessage = message.LastError,
        Message = InboxMapper.ToMessage(message)
    };
}
