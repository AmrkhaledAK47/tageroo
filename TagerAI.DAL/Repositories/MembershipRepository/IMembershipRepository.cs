using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.MembershipRepository;

public interface IMembershipRepository
{
    Task<TenantMembership?> GetActiveMembershipAsync(Guid userId, Guid? tenantId = null);
    Task<List<TenantMembership>> GetAllMembershipsAsync(Guid userId);
}
