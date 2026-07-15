using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Repositories.Messaging;

public sealed class ChannelActionDeliveryRepository : IChannelActionDeliveryRepository
{
    private readonly AppDbContext _context;

    public ChannelActionDeliveryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> EnqueueIfAbsentAsync(
        ChannelActionDelivery delivery,
        CancellationToken cancellationToken = default)
    {
        var affected = await _context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO channel_action_deliveries
                (id, tenant_id, channel_id, conversation_id, provider, action_type,
                 recipient_external_id, status, attempt_count, created_at)
            VALUES
                ({delivery.Id}, {delivery.TenantId}, {delivery.ChannelId}, {delivery.ConversationId},
                 {delivery.Provider}, {delivery.ActionType}, {delivery.RecipientExternalId},
                 {delivery.Status}, {delivery.AttemptCount}, {delivery.CreatedAt})
            ON CONFLICT (tenant_id, conversation_id, action_type)
                WHERE status IN ('pending', 'processing')
            DO NOTHING
            """, cancellationToken);

        return affected == 1;
    }

    public async Task<ChannelActionDelivery?> LeaseNextAsync(
        Guid leaseId,
        DateTimeOffset now,
        TimeSpan leaseDuration,
        CancellationToken cancellationToken = default)
    {
        var deliveries = _context.ChannelActionDeliveries.IgnoreQueryFilters();
        var candidateId = await deliveries
            .Where(delivery =>
                (delivery.Status == ChannelActionDeliveryStatuses.Pending ||
                 (delivery.Status == ChannelActionDeliveryStatuses.Processing && delivery.LeaseExpiresAt < now)) &&
                (delivery.NextAttemptAt == null || delivery.NextAttemptAt <= now))
            .OrderBy(delivery => delivery.CreatedAt)
            .Select(delivery => (Guid?)delivery.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (!candidateId.HasValue)
        {
            return null;
        }

        var affected = await deliveries
            .Where(delivery => delivery.Id == candidateId.Value &&
                (delivery.Status == ChannelActionDeliveryStatuses.Pending || delivery.LeaseExpiresAt < now))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(delivery => delivery.Status, ChannelActionDeliveryStatuses.Processing)
                .SetProperty(delivery => delivery.LeaseId, leaseId)
                .SetProperty(delivery => delivery.LeaseExpiresAt, now.Add(leaseDuration))
                .SetProperty(delivery => delivery.AttemptCount, delivery => delivery.AttemptCount + 1), cancellationToken);

        return affected == 1
            ? await deliveries.AsNoTracking().FirstAsync(delivery => delivery.Id == candidateId.Value, cancellationToken)
            : null;
    }

    public Task MarkCompletedAsync(
        Guid deliveryId,
        DateTimeOffset processedAt,
        CancellationToken cancellationToken = default)
    {
        return _context.ChannelActionDeliveries
            .IgnoreQueryFilters()
            .Where(delivery => delivery.Id == deliveryId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(delivery => delivery.Status, ChannelActionDeliveryStatuses.Completed)
                .SetProperty(delivery => delivery.ProcessedAt, processedAt)
                .SetProperty(delivery => delivery.NextAttemptAt, (DateTimeOffset?)null)
                .SetProperty(delivery => delivery.LeaseId, (Guid?)null)
                .SetProperty(delivery => delivery.LeaseExpiresAt, (DateTimeOffset?)null)
                .SetProperty(delivery => delivery.LastError, (string?)null), cancellationToken);
    }

    public Task MarkFailedAsync(
        Guid deliveryId,
        string error,
        DateTimeOffset? nextAttemptAt,
        bool deadLetter,
        CancellationToken cancellationToken = default)
    {
        var status = deadLetter
            ? ChannelActionDeliveryStatuses.DeadLetter
            : ChannelActionDeliveryStatuses.Pending;

        return _context.ChannelActionDeliveries
            .IgnoreQueryFilters()
            .Where(delivery => delivery.Id == deliveryId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(delivery => delivery.Status, status)
                .SetProperty(delivery => delivery.NextAttemptAt, deadLetter ? null : nextAttemptAt)
                .SetProperty(delivery => delivery.LeaseId, (Guid?)null)
                .SetProperty(delivery => delivery.LeaseExpiresAt, (DateTimeOffset?)null)
                .SetProperty(delivery => delivery.LastError, error), cancellationToken);
    }
}
