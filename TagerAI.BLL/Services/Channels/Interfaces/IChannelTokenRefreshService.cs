namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IChannelTokenRefreshService
{
    Task RefreshDueChannelsAsync(CancellationToken cancellationToken = default);
}
