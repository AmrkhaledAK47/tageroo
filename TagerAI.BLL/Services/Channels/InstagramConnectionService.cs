using System.Security.Cryptography;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;
using TagerAI.Common.GeneralResult;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Exceptions;
using TagerAI.DAL.Repositories.Messaging;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public sealed class InstagramConnectionService : IInstagramConnectionService
{
    private const string Provider = "instagram";
    private readonly IChannelOAuthStateRepository _stateRepository;
    private readonly IInstagramOAuthClient _oauthClient;
    private readonly IInstagramGraphApiClient _graphApiClient;
    private readonly IChannelTokenProtector _tokenProtector;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenantAccessor _tenantAccessor;
    private readonly InstagramSettings _settings;
    private readonly ILogger<InstagramConnectionService> _logger;

    public InstagramConnectionService(
        IChannelOAuthStateRepository stateRepository,
        IInstagramOAuthClient oauthClient,
        IInstagramGraphApiClient graphApiClient,
        IChannelTokenProtector tokenProtector,
        IUnitOfWork unitOfWork,
        ICurrentTenantAccessor tenantAccessor,
        IOptions<InstagramSettings> settings,
        ILogger<InstagramConnectionService> logger)
    {
        _stateRepository = stateRepository;
        _oauthClient = oauthClient;
        _graphApiClient = graphApiClient;
        _tokenProtector = tokenProtector;
        _unitOfWork = unitOfWork;
        _tenantAccessor = tenantAccessor;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<GeneralResult<InstagramConnectDto>> StartAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default)
    {
        var rawState = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        await _stateRepository.CreateAsync(new ChannelOAuthState
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            UserId = userId,
            Provider = Provider,
            StateHash = Hash(rawState),
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(_settings.OAuthStateLifetimeMinutes)
        }, cancellationToken);

        return GeneralResult<InstagramConnectDto>.Ok(new InstagramConnectDto
        {
            AuthorizationUrl = _oauthClient.BuildAuthorizationUrl(rawState)
        });
    }

    public async Task<(bool Success, string RedirectUrl)> CompleteAsync(string code, string state, CancellationToken cancellationToken = default)
    {
        var redirectBase = _settings.FrontendCompletionUrl;
        var storedState = await _stateRepository.ConsumeAsync(Hash(state), Provider, DateTimeOffset.UtcNow, cancellationToken);
        if (storedState is null)
        {
            return (false, AddResult(redirectBase, "error", "invalid_oauth_state"));
        }

        try
        {
            var token = await _oauthClient.ExchangeCodeAsync(code, cancellationToken);
            var account = await _graphApiClient.GetAccountAsync(token.AccessToken, cancellationToken);
            var existingChannel = await _unitOfWork.Channels.GetByExternalAccountIdGloballyAsync(
                Provider,
                account.Id,
                cancellationToken);

            if (existingChannel is not null && existingChannel.TenantId != storedState.TenantId)
            {
                _logger.LogWarning(
                    "Instagram account {InstagramAccountId} is already connected to another tenant; connection rejected for tenant {TenantId}",
                    account.Id,
                    storedState.TenantId);
                return (false, AddResult(redirectBase, "error", "instagram_account_already_connected"));
            }

            await _graphApiClient.SubscribeToWebhooksAsync(account.Id, token.AccessToken, cancellationToken);
            using var tenantScope = _tenantAccessor.UseTenant(storedState.TenantId, storedState.UserId);
            var channel = existingChannel ?? await _unitOfWork.Channels.GetByExternalAccountAsync(
                storedState.TenantId,
                Provider,
                account.Id);
            var now = DateTimeOffset.UtcNow;

            if (channel is null)
            {
                channel = new Channel
                {
                    Id = Guid.NewGuid(),
                    TenantId = storedState.TenantId,
                    Type = Provider,
                    ExternalAccountId = account.Id,
                    DisplayName = account.Username,
                    CreatedBy = storedState.UserId,
                    CreatedAt = now
                };
                await _unitOfWork.Channels.CreateAsync(channel);
            }

            channel.AccessToken = _tokenProtector.Protect(token.AccessToken);
            channel.DisplayName = string.IsNullOrWhiteSpace(account.Username)
                ? channel.DisplayName
                : account.Username;
            channel.RefreshToken = null;
            channel.TokenExpiresAt = token.ExpiresAt;
            channel.Status = ChannelStatuses.Connected;
            channel.UpdatedBy = storedState.UserId;
            channel.UpdatedAt = now;
            channel.DeletedAt = null;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.LogInformation(
                "Connected Instagram account {InstagramAccountId} and subscribed webhook fields for tenant {TenantId}",
                account.Id,
                storedState.TenantId);
            return (true, AddResult(redirectBase, "connected", null));
        }
        catch (ChannelExternalAccountConflictException exception)
        {
            _logger.LogWarning(
                exception,
                "Instagram channel connection rejected because its external account is already active for another tenant; tenant {TenantId}",
                storedState.TenantId);
            return (false, AddResult(redirectBase, "error", "instagram_account_already_connected"));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Instagram OAuth callback failed for tenant {TenantId}", storedState.TenantId);
            return (false, AddResult(redirectBase, "error", "instagram_connection_failed"));
        }
    }

    public async Task<GeneralResult<List<ChannelDto>>> GetChannelsAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var channels = await _unitOfWork.Channels.GetAllForTenantAsync(tenantId);
        return GeneralResult<List<ChannelDto>>.Ok(channels.Select(channel => new ChannelDto
        {
            Id = channel.Id,
            Type = channel.Type,
            ExternalAccountId = channel.ExternalAccountId,
            DisplayName = InboxMapper.EffectiveDisplayName(channel),
            Status = channel.Status,
            TokenExpiresAt = channel.TokenExpiresAt,
            CreatedAt = channel.CreatedAt
        }).ToList());
    }

    private static string Hash(string value) => Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value)));

    private static string AddResult(string url, string status, string? error)
    {
        var values = new Dictionary<string, string?> { ["instagram"] = status, ["error"] = error };
        return QueryHelpers.AddQueryString(url, values);
    }
}
