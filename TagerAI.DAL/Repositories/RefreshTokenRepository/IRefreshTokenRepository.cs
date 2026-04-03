using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.GenericRepository;

namespace TagerAI.DAL.Repositories.RefreshTokenRepository;

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
{
    Task<RefreshToken?> FindByTokenAsync(string token, CancellationToken cancellationToken = default);

    Task RevokeAllForUserAsync(Guid userId, DateTimeOffset revokedAt, CancellationToken cancellationToken = default);
}
