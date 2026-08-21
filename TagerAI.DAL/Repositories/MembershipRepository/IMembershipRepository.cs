using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.MembershipRepository;

public interface IMembershipRepository
{
    Task<TenantMembership?> GetActiveMembershipAsync(Guid userId, Guid? tenantId = null);
    Task<List<TenantMembership>> GetAllMembershipsAsync(Guid userId);
    Task<Tenant> GetTenantByIdAsync(Guid tenantid);
    Task UpdateAsync(TenantMembership member);
    Task DeleteAsync(TenantMembership member);

}
