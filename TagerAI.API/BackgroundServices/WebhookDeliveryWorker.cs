using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Repositories.Messaging;

namespace TagerAI.API.BackgroundServices;

public sealed class WebhookDeliveryWorker : BackgroundService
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
    private readonly ILogger<WebhookDeliveryWorker> _logger;

    public WebhookDeliveryWorker(IServiceScopeFactory scopeFactory, ILogger<WebhookDeliveryWorker> logger)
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
        var repository = scope.ServiceProvider.GetRequiredService<IWebhookDeliveryRepository>();
        var processor = scope.ServiceProvider.GetRequiredService<IWebhookDeliveryService>();
        var leaseId = Guid.NewGuid();
        var delivery = await repository.LeaseNextAsync(leaseId, DateTimeOffset.UtcNow, LeaseDuration, cancellationToken);
        if (delivery is null) return false;

        try
        {
            var tenantId = await processor.ProcessAsync(delivery, cancellationToken);
            await repository.MarkCompletedAsync(delivery.Id, tenantId, DateTimeOffset.UtcNow, cancellationToken);
        }
        catch (Exception exception)
        {
            var deadLetter = delivery.AttemptCount >= MaximumAttempts;
            var delay = RetryDelays[Math.Min(Math.Max(delivery.AttemptCount - 1, 0), RetryDelays.Length - 1)];
            await repository.MarkFailedAsync(delivery.Id, exception.Message, DateTimeOffset.UtcNow.Add(delay), deadLetter, cancellationToken);
            _logger.LogError(exception, "Webhook delivery {DeliveryId} failed on attempt {AttemptCount}; dead-letter: {DeadLetter}", delivery.Id, delivery.AttemptCount, deadLetter);
        }

        return true;
    }
}
