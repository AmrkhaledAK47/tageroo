using System.Security.Cryptography;
using System.Text;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.Messaging;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public sealed class WebhookDeliveryService : IWebhookDeliveryService
{
    private readonly IWebhookDeliveryRepository _deliveryRepository;
    private readonly IChannelProviderFactory _providerFactory;
    private readonly IWebhookOrchestrator _orchestrator;
    private readonly IMessageStatusService _messageStatusService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenantAccessor _tenantAccessor;

    public WebhookDeliveryService(
        IWebhookDeliveryRepository deliveryRepository,
        IChannelProviderFactory providerFactory,
        IWebhookOrchestrator orchestrator,
        IMessageStatusService messageStatusService,
        IUnitOfWork unitOfWork,
        ICurrentTenantAccessor tenantAccessor)
    {
        _deliveryRepository = deliveryRepository;
        _providerFactory = providerFactory;
        _orchestrator = orchestrator;
        _messageStatusService = messageStatusService;
        _unitOfWork = unitOfWork;
        _tenantAccessor = tenantAccessor;
    }

    public Task<bool> EnqueueAsync(string provider, string payload, CancellationToken cancellationToken = default)
    {
        var delivery = new WebhookDelivery
        {
            Id = Guid.NewGuid(),
            Provider = provider,
            BodyHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(payload))),
            Payload = payload,
            ReceivedAt = DateTimeOffset.UtcNow
        };
        return _deliveryRepository.EnqueueAsync(delivery, cancellationToken);
    }

    public async Task<Guid?> ProcessAsync(WebhookDelivery delivery, CancellationToken cancellationToken = default)
    {
        var provider = _providerFactory.GetProvider(delivery.Provider);
        var events = provider.ParseWebhookEvents(delivery.Payload);
        Guid? resolvedTenantId = null;

        foreach (var webhookEvent in events)
        {
            var externalAccountId = webhookEvent.IncomingMessage?.ExternalAccountId ?? webhookEvent.StatusUpdate?.ExternalAccountId;
            if (string.IsNullOrWhiteSpace(externalAccountId)) continue;

            var channel = await _unitOfWork.Channels.GetByExternalAccountIdGloballyAsync(delivery.Provider, externalAccountId)
                ?? throw new InvalidOperationException($"No channel is registered for provider account '{externalAccountId}'.");

            resolvedTenantId ??= channel.TenantId;
            if (resolvedTenantId != channel.TenantId)
            {
                resolvedTenantId = null;
            }

            if (webhookEvent.EventType == WebhookEventTypes.IncomingMessage && webhookEvent.IncomingMessage is not null)
            {
                await _orchestrator.HandleIncomingMessageAsync(channel.TenantId, webhookEvent.IncomingMessage, cancellationToken);
            }
            else if (webhookEvent.EventType == WebhookEventTypes.MessageStatus && webhookEvent.StatusUpdate is not null)
            {
                using var tenantScope = _tenantAccessor.UseTenant(channel.TenantId);
                await _messageStatusService.ApplyAsync(channel.TenantId, channel.Id, webhookEvent.StatusUpdate, cancellationToken);
            }
        }

        return resolvedTenantId;
    }
}
