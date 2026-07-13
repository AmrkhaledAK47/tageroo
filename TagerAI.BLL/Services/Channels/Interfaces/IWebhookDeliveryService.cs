namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IWebhookDeliveryService
{
    Task<bool> EnqueueAsync(string provider, string payload, CancellationToken cancellationToken = default);
    Task<Guid?> ProcessAsync(DAL.Data.Models.WebhookDelivery delivery, CancellationToken cancellationToken = default);
}
