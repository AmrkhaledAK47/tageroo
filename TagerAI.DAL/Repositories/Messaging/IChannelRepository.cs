using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IChannelRepository
{
    /// <summary>
    /// Gets a channel by its identifier within the specified tenant.
    /// </summary>
    Task<Channel?> GetByIdAsync(
        Guid tenantId,
        Guid channelId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a channel by type and external account ID across ALL tenants.
    /// Intentional cross-tenant query used only by trusted infrastructure flows:
    /// webhook tenant resolution and OAuth channel ownership validation.
    /// </summary>
    Task<Channel?> GetByExternalAccountIdGloballyAsync(
        string channelType,
        string externalAccountId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a channel by its external platform account identifier within the specified tenant.
    /// </summary>
    Task<Channel?> GetByExternalAccountAsync(Guid tenantId, string channelType, string externalAccountId);

    /// <summary>
    /// Gets all active channels connected to the specified tenant.
    /// </summary>
    Task<List<Channel>> GetAllForTenantAsync(Guid tenantId);

    Task<List<Channel>> GetExpiringGloballyAsync(DateTimeOffset expiresBefore, CancellationToken cancellationToken = default);

    Task<List<Channel>> GetLegacyTokenChannelsGloballyAsync(CancellationToken cancellationToken = default);

    Task<List<Channel>> GetMissingDisplayNameGloballyAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a channel to the current unit of work.
    /// </summary>
    Task<Channel> CreateAsync(Channel channel);

    /// <summary>
    /// Marks a channel for update in the current unit of work.
    /// </summary>
    Task UpdateAsync(Channel channel);
}
