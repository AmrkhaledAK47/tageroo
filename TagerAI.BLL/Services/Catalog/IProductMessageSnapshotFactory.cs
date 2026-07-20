using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Catalog;

public interface IProductMessageSnapshotFactory
{
    Task<IReadOnlyList<MessageProductAttachment>> CreateAsync(
        Guid tenantId,
        Guid messageId,
        IReadOnlyList<Guid> productIds,
        CancellationToken cancellationToken = default);
}
