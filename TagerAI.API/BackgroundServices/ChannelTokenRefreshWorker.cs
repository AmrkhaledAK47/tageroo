using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.BackgroundServices;

public sealed class ChannelTokenRefreshWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ChannelTokenRefreshWorker> _logger;

    public ChannelTokenRefreshWorker(IServiceScopeFactory scopeFactory, ILogger<ChannelTokenRefreshWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RefreshAsync(stoppingToken);
        using var timer = new PeriodicTimer(TimeSpan.FromHours(12));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RefreshAsync(stoppingToken);
        }
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IChannelTokenRefreshService>().RefreshDueChannelsAsync(cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(exception, "Channel token refresh cycle failed");
        }
    }
}
