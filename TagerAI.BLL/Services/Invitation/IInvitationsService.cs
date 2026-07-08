using System.ComponentModel.DataAnnotations;
using TagerAI.BLL.DTOs;
using TagerAI.DAL.Data.Models.Invitation;

namespace TagerAI.BLL
{
    public interface IInvitationsService 
    {
        Task<InvitationResult> CreateInvitationAsync(Guid tenantId, Guid invitedByUserId, string email, string role);

        Task<List<Invitation>> GetAllInvitByTenantAsync(Guid tenantId, InvitationStatus? status = null);
        InvitationResponseDto MapToDto(Invitation i);
    }
}
