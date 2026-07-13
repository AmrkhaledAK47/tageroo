using Microsoft.EntityFrameworkCore;
using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Notifications.Enums;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Repositories.Notifications;

public sealed class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _context;

    public NotificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateChannelDisconnectedForOwnersAsync(Guid tenantId, Guid channelId, string message, CancellationToken cancellationToken = default)
    {
        var ownerIds = await _context.TenantMemberships
            .Where(membership => membership.TenantId == tenantId && membership.Role == TenantRoles.Owner && membership.Status == MembershipStatuses.Active)
            .Select(membership => membership.UserId)
            .ToListAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;
        foreach (var ownerId in ownerIds)
        {
            _context.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                UserId = ownerId,
                Type = NotificationTypes.ChannelDisconnected,
                Title = "Reconnect Instagram",
                Message = message,
                EntityType = NotificationEntityTypes.Channel,
                EntityId = channelId,
                CreatedAt = now
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
