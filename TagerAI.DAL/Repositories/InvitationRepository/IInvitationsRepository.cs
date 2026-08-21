using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models.Invitation;

namespace TagerAI.DAL.Repositories.InvitationRepository
{
    public interface IInvitationsRepository
    {
        Task<List<Invitation>> GetAllByTenantAsync(Guid tenantId, InvitationStatus? status = null);

        Task AddAsync(Invitation invitation);

        Task<Invitation> GetPendingInvitation(Guid tenantId, string email);

        Task UpdateInvitation(Invitation invit);

        Task DeleteInvitation(Invitation invit);

        Task<Invitation?> GetByTokenHashAsync(string tokenHash);
        Task<Invitation?> GetPendingByEmailAsync(Guid tenantId, string email);

        Task<List<Invitation>?> GetAllPendingInvitation(string email);

        Task<Invitation?> GetAcceptedByEmailAndTenantAsync(string email, Guid tenantid);

    }
}
