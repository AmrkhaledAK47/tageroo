using Microsoft.EntityFrameworkCore;
using Npgsql;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Repositories.Messaging;

public class WebhookDeliveryRepository : IWebhookDeliveryRepository
{
    private readonly AppDbContext _context;

    public WebhookDeliveryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> EnqueueAsync(WebhookDelivery delivery, CancellationToken cancellationToken = default)
    {
        _context.WebhookDeliveries.Add(delivery);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _context.Entry(delivery).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<WebhookDelivery?> LeaseNextAsync(
        Guid leaseId,
        DateTimeOffset now,
        TimeSpan leaseDuration,
        CancellationToken cancellationToken = default)
    {
        var candidateId = await _context.WebhookDeliveries
            .Where(delivery =>
                (delivery.Status == WebhookDeliveryStatuses.Pending ||
                 (delivery.Status == WebhookDeliveryStatuses.Processing && delivery.LeaseExpiresAt < now)) &&
                (delivery.NextAttemptAt == null || delivery.NextAttemptAt <= now))
            .OrderBy(delivery => delivery.ReceivedAt)
            .Select(delivery => (Guid?)delivery.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (!candidateId.HasValue)
        {
            return null;
        }

        var leaseExpiresAt = now.Add(leaseDuration);
        var affected = await _context.WebhookDeliveries
            .Where(delivery => delivery.Id == candidateId.Value &&
                (delivery.Status == WebhookDeliveryStatuses.Pending || delivery.LeaseExpiresAt < now))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(delivery => delivery.Status, WebhookDeliveryStatuses.Processing)
                .SetProperty(delivery => delivery.LeaseId, leaseId)
                .SetProperty(delivery => delivery.LeaseExpiresAt, leaseExpiresAt)
                .SetProperty(delivery => delivery.AttemptCount, delivery => delivery.AttemptCount + 1), cancellationToken);

        return affected == 1
            ? await _context.WebhookDeliveries.AsNoTracking().FirstAsync(delivery => delivery.Id == candidateId.Value, cancellationToken)
            : null;
    }

    public Task MarkCompletedAsync(Guid deliveryId, Guid? tenantId, DateTimeOffset processedAt, CancellationToken cancellationToken = default)
    {
        return _context.WebhookDeliveries
            .Where(delivery => delivery.Id == deliveryId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(delivery => delivery.Status, WebhookDeliveryStatuses.Completed)
                .SetProperty(delivery => delivery.ResolvedTenantId, tenantId)
                .SetProperty(delivery => delivery.ProcessedAt, processedAt)
                .SetProperty(delivery => delivery.LeaseId, (Guid?)null)
                .SetProperty(delivery => delivery.LeaseExpiresAt, (DateTimeOffset?)null)
                .SetProperty(delivery => delivery.LastError, (string?)null), cancellationToken);
    }

    public Task MarkFailedAsync(Guid deliveryId, string error, DateTimeOffset nextAttemptAt, bool deadLetter, CancellationToken cancellationToken = default)
    {
        var status = deadLetter ? WebhookDeliveryStatuses.DeadLetter : WebhookDeliveryStatuses.Pending;

        return _context.WebhookDeliveries
            .Where(delivery => delivery.Id == deliveryId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(delivery => delivery.Status, status)
                .SetProperty(delivery => delivery.NextAttemptAt, deadLetter ? null : nextAttemptAt)
                .SetProperty(delivery => delivery.LeaseId, (Guid?)null)
                .SetProperty(delivery => delivery.LeaseExpiresAt, (DateTimeOffset?)null)
                .SetProperty(delivery => delivery.LastError, error), cancellationToken);
    }
}
