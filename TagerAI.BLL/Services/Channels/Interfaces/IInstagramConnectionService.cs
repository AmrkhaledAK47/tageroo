using TagerAI.BLL.DTOs.Channels;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IInstagramConnectionService
{
    Task<GeneralResult<InstagramConnectDto>> StartAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);
    Task<(bool Success, string RedirectUrl)> CompleteAsync(string code, string state, CancellationToken cancellationToken = default);
    Task<GeneralResult<List<ChannelDto>>> GetChannelsAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
