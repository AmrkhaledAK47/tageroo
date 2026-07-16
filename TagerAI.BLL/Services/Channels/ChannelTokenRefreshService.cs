using Microsoft.Extensions.Logging;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;
using TagerAI.DAL.Repositories.Notifications;

namespace TagerAI.BLL.Services.Channels;

public sealed class ChannelTokenRefreshService : IChannelTokenRefreshService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IChannelProviderFactory _providerFactory;
    private readonly IChannelTokenProtector _tokenProtector;
    private readonly IInstagramGraphApiClient _instagramGraphApiClient;
    private readonly ICurrentTenantAccessor _tenantAccessor;
    private readonly IInboxHubService _hubService;
    private readonly INotificationRepository _notificationRepository;
    private readonly ILogger<ChannelTokenRefreshService> _logger;

    public ChannelTokenRefreshService(
        IUnitOfWork unitOfWork,
        IChannelProviderFactory providerFactory,
        IChannelTokenProtector tokenProtector,
        IInstagramGraphApiClient instagramGraphApiClient,
        ICurrentTenantAccessor tenantAccessor,
        IInboxHubService hubService,
        INotificationRepository notificationRepository,
        ILogger<ChannelTokenRefreshService> logger)
    {
        _unitOfWork = unitOfWork;
        _providerFactory = providerFactory;
        _tokenProtector = tokenProtector;
        _instagramGraphApiClient = instagramGraphApiClient;
        _tenantAccessor = tenantAccessor;
        _hubService = hubService;
        _notificationRepository = notificationRepository;
        _logger = logger;
    }

    public async Task RefreshDueChannelsAsync(CancellationToken cancellationToken = default)
    {
        var legacyChannels = await _unitOfWork.Channels.GetLegacyTokenChannelsGloballyAsync(cancellationToken);
        foreach (var channel in legacyChannels)
        {
            await MarkExpiredAsync(channel, "Legacy plaintext channel token requires reconnection.", cancellationToken);
        }

        var channels = await _unitOfWork.Channels.GetExpiringGloballyAsync(DateTimeOffset.UtcNow.AddDays(7), cancellationToken);
        foreach (var channel in channels.Where(channel => _tokenProtector.IsProtected(channel.AccessToken)))
        {
            using var tenantScope = _tenantAccessor.UseTenant(channel.TenantId);
            try
            {
                var refreshValue = !string.IsNullOrWhiteSpace(channel.RefreshToken) && _tokenProtector.IsProtected(channel.RefreshToken)
                    ? _tokenProtector.Unprotect(channel.RefreshToken)
                    : _tokenProtector.Unprotect(channel.AccessToken);
                var provider = _providerFactory.GetProvider(channel.Type);
                var refreshed = await provider.RefreshAccessTokenAsync(refreshValue, cancellationToken);
                channel.AccessToken = _tokenProtector.Protect(refreshed.NewAccessToken);
                channel.TokenExpiresAt = refreshed.ExpiresAt;
                channel.Status = ChannelStatuses.Connected;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Token refresh failed for channel {ChannelId}", channel.Id);
                await MarkExpiredAsync(channel, "Instagram token refresh failed.", cancellationToken);
            }
        }

        await SyncMissingDisplayNamesAsync(cancellationToken);
    }

    private async Task SyncMissingDisplayNamesAsync(CancellationToken cancellationToken)
    {
        var channels = await _unitOfWork.Channels.GetMissingDisplayNameGloballyAsync(cancellationToken);
        foreach (var channel in channels.Where(channel => _tokenProtector.IsProtected(channel.AccessToken)))
        {
            using var tenantScope = _tenantAccessor.UseTenant(channel.TenantId);
            try
            {
                var account = await _instagramGraphApiClient.GetAccountAsync(
                    _tokenProtector.Unprotect(channel.AccessToken),
                    cancellationToken);
                if (!string.Equals(account.Id, channel.ExternalAccountId, StringComparison.Ordinal))
                {
                    _logger.LogWarning(
                        "Instagram profile sync returned a different account for channel {ChannelId}",
                        channel.Id);
                    continue;
                }

                if (string.IsNullOrWhiteSpace(account.Username))
                {
                    continue;
                }

                channel.DisplayName = account.Username;
                channel.UpdatedAt = DateTimeOffset.UtcNow;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(
                    exception,
                    "Instagram profile metadata sync failed for channel {ChannelId}",
                    channel.Id);
            }
        }
    }

    private async Task MarkExpiredAsync(Channel channel, string reason, CancellationToken cancellationToken)
    {
        using var tenantScope = _tenantAccessor.UseTenant(channel.TenantId);
        channel.Status = ChannelStatuses.Expired;
        channel.UpdatedAt = DateTimeOffset.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _notificationRepository.CreateChannelDisconnectedForOwnersAsync(channel.TenantId, channel.Id, reason, cancellationToken);
        await _hubService.SendChannelStatusChangedAsync(channel.TenantId, new ChannelStatusChangedDto
        {
            ChannelId = channel.Id,
            Status = channel.Status
        }, cancellationToken);
        _logger.LogWarning("Channel {ChannelId} marked expired: {Reason}", channel.Id, reason);
    }
}
