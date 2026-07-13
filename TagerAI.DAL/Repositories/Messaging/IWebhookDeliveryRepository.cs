using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IWebhookDeliveryRepository
{
    Task<bool> EnqueueAsync(WebhookDelivery delivery, CancellationToken cancellationToken = default);

    Task<WebhookDelivery?> LeaseNextAsync(Guid leaseId, DateTimeOffset now, TimeSpan leaseDuration, CancellationToken cancellationToken = default);

    Task MarkCompletedAsync(Guid deliveryId, Guid? tenantId, DateTimeOffset processedAt, CancellationToken cancellationToken = default);

    Task MarkFailedAsync(Guid deliveryId, string error, DateTimeOffset nextAttemptAt, bool deadLetter, CancellationToken cancellationToken = default);
}
