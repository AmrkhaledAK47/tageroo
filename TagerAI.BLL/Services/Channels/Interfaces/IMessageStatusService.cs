using TagerAI.BLL.DTOs.Channels;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IMessageStatusService
{
    Task<Guid?> ApplyAsync(Guid tenantId, Guid channelId, MessageStatusUpdateDto update, CancellationToken cancellationToken = default);
}
