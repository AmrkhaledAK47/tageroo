using TagerAI.BLL.Services.Channels.Exceptions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Repositories.Messaging;

namespace TagerAI.API.BackgroundServices;

public sealed class ChannelActionDeliveryWorker : BackgroundService
{
    private const int MaximumAttempts = 8;
    private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4),
        TimeSpan.FromSeconds(8),
        TimeSpan.FromSeconds(16),
        TimeSpan.FromSeconds(30)
    ];

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ChannelActionDeliveryWorker> _logger;

    public ChannelActionDeliveryWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<ChannelActionDeliveryWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var processed = await TryProcessNextAsync(stoppingToken);
            if (!processed)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(500), stoppingToken);
            }
        }
    }

    private async Task<bool> TryProcessNextAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IChannelActionDeliveryRepository>();
        var processor = scope.ServiceProvider.GetRequiredService<IChannelActionDeliveryService>();
        var leaseId = Guid.NewGuid();
        var delivery = await repository.LeaseNextAsync(
            leaseId,
            DateTimeOffset.UtcNow,
            LeaseDuration,
            cancellationToken);

        if (delivery is null)
        {
            return false;
        }

        try
        {
            await processor.ProcessAsync(delivery, cancellationToken);
            await repository.MarkCompletedAsync(delivery.Id, DateTimeOffset.UtcNow, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            var providerException = exception as ChannelProviderException;
            var isTransient = providerException?.IsTransient == true;
            var deadLetter = !isTransient || delivery.AttemptCount >= MaximumAttempts;
            var retryDelay = providerException?.RetryAfter ??
                RetryDelays[Math.Min(Math.Max(delivery.AttemptCount - 1, 0), RetryDelays.Length - 1)];
            DateTimeOffset? nextAttemptAt = deadLetter
                ? null
                : DateTimeOffset.UtcNow.Add(retryDelay);

            await repository.MarkFailedAsync(
                delivery.Id,
                exception.Message,
                nextAttemptAt,
                deadLetter,
                cancellationToken);

            _logger.LogError(
                exception,
                "Channel action delivery {DeliveryId} failed on attempt {AttemptCount}; transient: {Transient}; dead-letter: {DeadLetter}",
                delivery.Id,
                delivery.AttemptCount,
                isTransient,
                deadLetter);
        }

        return true;
    }
}
