using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IChannelActionDeliveryRepository
{
    Task<bool> EnqueueIfAbsentAsync(ChannelActionDelivery delivery, CancellationToken cancellationToken = default);

    Task<ChannelActionDelivery?> LeaseNextAsync(
        Guid leaseId,
        DateTimeOffset now,
        TimeSpan leaseDuration,
        CancellationToken cancellationToken = default);

    Task MarkCompletedAsync(Guid deliveryId, DateTimeOffset processedAt, CancellationToken cancellationToken = default);

    Task MarkFailedAsync(
        Guid deliveryId,
        string error,
        DateTimeOffset? nextAttemptAt,
        bool deadLetter,
        CancellationToken cancellationToken = default);
}
