using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Repositories.MembershipRepository;

public class MembershipRepository : IMembershipRepository
{
    private readonly AppDbContext _context;

    public MembershipRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task<TenantMembership?> GetActiveMembershipAsync(Guid userId, Guid? tenantId = null)
    {
        var query = _context.TenantMemberships
            .Include(m => m.Tenant)
            .Where(m => m.UserId == userId && m.Status == MembershipStatuses.Active);

        if (tenantId.HasValue)
            query = query.Where(m => m.TenantId == tenantId.Value);

        return await query.FirstOrDefaultAsync();
    }

    public async Task<List<TenantMembership>> GetAllMembershipsAsync(Guid userId)
    {
        return await _context.TenantMemberships
            .Include(m => m.Tenant)
            .Where(m => m.UserId == userId
                     && m.Status == MembershipStatuses.Active
                     && m.Tenant.DeletedAt == null)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }
}
