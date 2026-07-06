using Microsoft.EntityFrameworkCore;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Repositories.MembershipRepository;

public class MembershipRepository : IMembershipRepository
{
    private readonly AppDbContext _context;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;

    public MembershipRepository(AppDbContext context, ICurrentTenantAccessor currentTenantAccessor)
    {
        _context = context;
        _currentTenantAccessor = currentTenantAccessor;
    }


    public async Task<TenantMembership?> GetActiveMembershipAsync(Guid userId, Guid? tenantId = null)
    {
        using var userContext = _currentTenantAccessor.UseUser(userId);
        using var tenantFilterSuppression = _currentTenantAccessor.SuppressTenantFilter();

        var query = _context.TenantMemberships
            .Include(m => m.Tenant)
            .Where(m => m.UserId == userId && m.Status == MembershipStatuses.Active);

        if (tenantId.HasValue)
            query = query.Where(m => m.TenantId == tenantId.Value);

        return await query.FirstOrDefaultAsync();
    }

    public async Task<List<TenantMembership>> GetAllMembershipsAsync(Guid userId)
    {
        using var userContext = _currentTenantAccessor.UseUser(userId);
        using var tenantFilterSuppression = _currentTenantAccessor.SuppressTenantFilter();

        return await _context.TenantMemberships
            .Include(m => m.Tenant)
            .Where(m => m.UserId == userId
                     && m.Status == MembershipStatuses.Active
                     && m.Tenant.DeletedAt == null)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }
}
