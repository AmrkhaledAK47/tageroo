using System;
using System.Threading;
using System.Threading.Tasks;

namespace TagerAI.BLL.Services.Notifications;

public interface INotificationRecipientResolver
{
    Task<Guid?> ResolveRecipientAsync(Guid tenantId, Guid conversationId, CancellationToken ct = default);
}
