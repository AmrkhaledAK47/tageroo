using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IChannelActionDeliveryService
{
    Task ProcessAsync(ChannelActionDelivery delivery, CancellationToken cancellationToken = default);
}
