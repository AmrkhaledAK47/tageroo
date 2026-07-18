using System.ComponentModel.DataAnnotations;
using TagerAI.BLL.DTOs;
using TagerAI.BLL.DTOs.Invitation;
using TagerAI.BLL.Services.Invitation;
using TagerAI.DAL.Data.Models.Invitation;

namespace TagerAI.BLL
{
    public interface IInvitationsService 
    {
        Task<InvitationResult> CreateInvitationAsync(Guid tenantId, Guid invitedByUserId, string email, string role);

        Task<List<Invitation>> GetAllInvitByTenantAsync(Guid tenantId, InvitationStatus? status = null);
        InvitationResponseDto MapToDto(Invitation i);
       Task<AcceptInvitationResult> AcceptInvitationAsync(string rawToken, string password);
        //Task<List<AllUserInvitationsDTO>> GetAcceptedByEmailAndTenantAsync(string email);

        Task<InvitationResult> UpdateMemberRoleAsync(Guid tenantId, string email, string role);
        Task<InvitationResult> DeleteMemberRoleAsync(Guid tenantId, string email);

    }
}
