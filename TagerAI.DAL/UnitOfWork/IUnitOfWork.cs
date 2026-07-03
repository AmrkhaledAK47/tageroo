using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.GenericRepository;
using TagerAI.DAL.Repositories.RefreshTokenRepository;

namespace TagerAI.DAL.UnitOfWork;

public interface IUnitOfWork
{
    IGenericRepository<Tenant> Tenants { get; }

    IGenericRepository<ApplicationUser> Users { get; }

    IRefreshTokenRepository RefreshTokens { get; }


    IGenericRepository<TenantMembership> TenantMemberships {  get; }

    IGenericRepository<TenantFeature> TenantFeatures { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
