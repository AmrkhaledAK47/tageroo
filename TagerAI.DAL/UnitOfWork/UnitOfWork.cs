using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.GenericRepository;
using TagerAI.DAL.Repositories.MembershipRepository;
using TagerAI.DAL.Repositories.RefreshTokenRepository;

namespace TagerAI.DAL.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Tenants = new GenericRepository<Tenant>(context);
        Users = new GenericRepository<ApplicationUser>(context);
        RefreshTokens = new RefreshTokenRepository(context);
        TenantMemberships  =new GenericRepository<TenantMembership>(context);
        TenantFeatures = new GenericRepository<TenantFeature>(context);
    }

    public IGenericRepository<Tenant> Tenants { get; }

    public IGenericRepository<ApplicationUser> Users { get; }

    public IRefreshTokenRepository RefreshTokens { get; }

    public IGenericRepository<TenantMembership> TenantMemberships { get; }

    public IGenericRepository<TenantFeature> TenantFeatures { get; }
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
