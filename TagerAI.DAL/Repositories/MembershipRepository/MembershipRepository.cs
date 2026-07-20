using Microsoft.EntityFrameworkCore;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.DAL.Repositories.MembershipRepository;

public class MembershipRepository : IMembershipRepository
{
    private readonly AppDbContext _context;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;
    private readonly IUnitOfWork _unitOfWork;

    public MembershipRepository(AppDbContext context, ICurrentTenantAccessor currentTenantAccessor, IUnitOfWork unitOfWork)
    {
        _context = context;
        _currentTenantAccessor = currentTenantAccessor;
        _unitOfWork = unitOfWork;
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

    public async Task<Tenant> GetTenantByIdAsync(Guid tenantid)
    {
        var tenant = await _context.Tenants.FirstOrDefaultAsync(e => e.Id == tenantid);
        if (tenant is null)
            throw new KeyNotFoundException($"Tenant '{tenantid}' was not found.");

        return tenant;
    }

    
    public async Task UpdateAsync(TenantMembership membership)
    {
         _context.TenantMemberships.Update(membership);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(TenantMembership member)
    {
        _context.TenantMemberships.Remove(member);
        await _unitOfWork.SaveChangesAsync();
    }

}
