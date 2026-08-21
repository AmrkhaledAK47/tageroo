using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Exceptions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public sealed class ChannelActionDeliveryService : IChannelActionDeliveryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IChannelProviderFactory _providerFactory;
    private readonly IChannelTokenProtector _tokenProtector;
    private readonly ICurrentTenantAccessor _tenantAccessor;
    private readonly IInboxHubService _hubService;

    public ChannelActionDeliveryService(
        IUnitOfWork unitOfWork,
        IChannelProviderFactory providerFactory,
        IChannelTokenProtector tokenProtector,
        ICurrentTenantAccessor tenantAccessor,
        IInboxHubService hubService)
    {
        _unitOfWork = unitOfWork;
        _providerFactory = providerFactory;
        _tokenProtector = tokenProtector;
        _tenantAccessor = tenantAccessor;
        _hubService = hubService;
    }

    public async Task ProcessAsync(
        ChannelActionDelivery delivery,
        CancellationToken cancellationToken = default)
    {
        using var tenantScope = _tenantAccessor.UseTenant(delivery.TenantId);

        if (delivery.ActionType != ChannelActionTypes.MarkSeen)
        {
            throw new InvalidOperationException($"Unsupported channel action '{delivery.ActionType}'.");
        }

        if (string.IsNullOrWhiteSpace(delivery.RecipientExternalId))
        {
            throw new InvalidOperationException(
                $"Channel action {delivery.Id} has no external recipient identifier.");
        }

        var channel = await _unitOfWork.Channels.GetByIdAsync(
            delivery.TenantId,
            delivery.ChannelId,
            cancellationToken);

        if (channel is null || channel.Type != delivery.Provider)
        {
            throw new InvalidOperationException(
                $"Channel {delivery.ChannelId} is unavailable for channel action {delivery.Id}.");
        }

        if (channel.Status != ChannelStatuses.Connected)
        {
            throw new InvalidOperationException(
                $"Channel {channel.Id} is not connected and cannot process channel action {delivery.Id}.");
        }

        if (!_tokenProtector.IsProtected(channel.AccessToken))
        {
            await ExpireChannelAsync(channel, cancellationToken);
            throw new InvalidOperationException(
                $"Channel {channel.Id} must be reconnected before processing channel action {delivery.Id}.");
        }

        var provider = _providerFactory.GetProvider(channel.Type);
        var accessToken = _tokenProtector.Unprotect(channel.AccessToken);

        try
        {
            await provider.MarkSeenAsync(
                channel.ExternalAccountId,
                delivery.RecipientExternalId,
                accessToken,
                cancellationToken);
        }
        catch (ChannelProviderException exception) when (exception.IsAuthenticationFailure)
        {
            await ExpireChannelAsync(channel, cancellationToken);
            throw;
        }
    }

    private async Task ExpireChannelAsync(Channel channel, CancellationToken cancellationToken)
    {
        if (channel.Status == ChannelStatuses.Expired)
        {
            return;
        }

        channel.Status = ChannelStatuses.Expired;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _hubService.SendChannelStatusChangedAsync(
            channel.TenantId,
            new ChannelStatusChangedDto
            {
                ChannelId = channel.Id,
                Status = channel.Status
            },
            cancellationToken);
    }
}
