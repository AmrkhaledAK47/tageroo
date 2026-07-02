using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IChannelRepository
{
    /// <summary>
    /// Gets a channel by its identifier within the specified tenant.
    /// </summary>
    Task<Channel?> GetByIdAsync(Guid tenantId, Guid channelId);

    
    Task<Channel?> GetByExternalAccountIdGloballyAsync(string channelType, string externalAccountId);

    /// <summary>
    /// Gets a channel by its external platform account identifier within the specified tenant.
    /// </summary>
    Task<Channel?> GetByExternalAccountAsync(Guid tenantId, string channelType, string externalAccountId);

    /// <summary>
    /// Gets all active channels connected to the specified tenant.
    /// </summary>
    Task<List<Channel>> GetAllForTenantAsync(Guid tenantId);

    /// <summary>
    /// Adds a channel to the current unit of work.
    /// </summary>
    Task<Channel> CreateAsync(Channel channel);

    /// <summary>
    /// Marks a channel for update in the current unit of work.
    /// </summary>
    Task UpdateAsync(Channel channel);
}
