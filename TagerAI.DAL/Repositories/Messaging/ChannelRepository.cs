using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public class ChannelRepository : IChannelRepository
{
    private readonly AppDbContext _context;

    public ChannelRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Channel?> GetByIdAsync(
        Guid tenantId,
        Guid channelId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Channels
            .FirstOrDefaultAsync(
                channel => channel.TenantId == tenantId && channel.Id == channelId,
                cancellationToken);
    }

    public async Task<Channel?> GetByExternalAccountIdGloballyAsync(
        string channelType,
        string externalAccountId,
        CancellationToken cancellationToken = default)
    {
        // Intentional cross-tenant lookup for webhook routing and OAuth ownership checks.
        return await _context.Channels
            .IgnoreQueryFilters()
            .Where(channel =>
                channel.Type == channelType &&
                channel.ExternalAccountId == externalAccountId &&
                channel.DeletedAt == null)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Channel?> GetByExternalAccountAsync(Guid tenantId, string channelType, string externalAccountId)
    {
        return await _context.Channels
            .FirstOrDefaultAsync(channel =>
                channel.TenantId == tenantId &&
                channel.Type == channelType &&
                channel.ExternalAccountId == externalAccountId);
    }

    public async Task<List<Channel>> GetAllForTenantAsync(Guid tenantId)
    {
        return await _context.Channels
            .Where(channel => channel.TenantId == tenantId)
            .ToListAsync();
    }

    public Task<List<Channel>> GetExpiringGloballyAsync(DateTimeOffset expiresBefore, CancellationToken cancellationToken = default)
    {
        return _context.Channels
            .IgnoreQueryFilters()
            .Where(channel =>
                channel.DeletedAt == null &&
                channel.Status == Data.Models.Messaging.Enums.ChannelStatuses.Connected &&
                channel.TokenExpiresAt != null &&
                channel.TokenExpiresAt <= expiresBefore)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Channel>> GetLegacyTokenChannelsGloballyAsync(CancellationToken cancellationToken = default)
    {
        return _context.Channels
            .IgnoreQueryFilters()
            .Where(channel => channel.DeletedAt == null && channel.Status == Data.Models.Messaging.Enums.ChannelStatuses.Connected && !channel.AccessToken.StartsWith("v1."))
            .ToListAsync(cancellationToken);
    }

    public Task<List<Channel>> GetMissingDisplayNameGloballyAsync(CancellationToken cancellationToken = default)
    {
        return _context.Channels
            .IgnoreQueryFilters()
            .Where(channel =>
                channel.DeletedAt == null &&
                channel.Status == Data.Models.Messaging.Enums.ChannelStatuses.Connected &&
                channel.Type == Data.Models.Messaging.Enums.ChannelTypes.Instagram &&
                (channel.DisplayName == null || channel.DisplayName == string.Empty))
            .ToListAsync(cancellationToken);
    }

    public async Task<Channel> CreateAsync(Channel channel)
    {
        await _context.Channels.AddAsync(channel);

        return channel;
    }

    public Task UpdateAsync(Channel channel)
    {
        _context.Channels.Update(channel);

        return Task.CompletedTask;
    }
}
