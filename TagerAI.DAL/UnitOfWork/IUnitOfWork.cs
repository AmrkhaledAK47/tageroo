using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.GenericRepository;
using TagerAI.DAL.Repositories.RefreshTokenRepository;

namespace TagerAI.DAL.UnitOfWork;

public interface IUnitOfWork
{
    IGenericRepository<Tenant> Tenants { get; }

    IGenericRepository<ApplicationUser> Users { get; }

    IRefreshTokenRepository RefreshTokens { get; }



    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
