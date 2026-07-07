using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models.Invitation;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.DAL.Repositories.InvitationRepository
{
    public class InvitationsRepository : IInvitationsRepository
    {
        private readonly AppDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public InvitationsRepository(AppDbContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }
        public async Task AddAsync(Invitation invitation)
        {
            await _context.AddAsync(invitation);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<Invitation>> GetAllByTenantAsync(Guid tenantId, InvitationStatus? status = null)
        {
            var query = _context.Invitations.Where(i => i.TenantId == tenantId);

            if (status.HasValue)
                query = query.Where(i => i.Status == status.Value);

            return await query.OrderByDescending(i => i.CreatedAt).ToListAsync();
        }
        public async Task<Invitation?> GetPendingByEmailAsync(Guid tenantId, string email)
        {
            return await _context.Invitations.
                FirstOrDefaultAsync(e => e.TenantId == tenantId &&
                e.Email == email && 
                e.Status == InvitationStatus.Pending);
        }

        public async Task<Invitation?> GetByTokenHashAsync(string tokenHash)
        {
            return await _context.Invitations.
                Include(e => e.TenantId).
                Include(e => e.Role).FirstOrDefaultAsync(e => e.TokenHash == tokenHash);
        }

        public async Task<Invitation?> GetPendingInvitation(Guid tenantId, string email)
        {
            return await _context.Invitations.
                FirstOrDefaultAsync(e => e.TenantId == tenantId && 
                e.Email == email && e.Status == InvitationStatus.Pending);
        }

        public async Task UpdateInvitation(Invitation invit)
        {
             _context.Invitations.Update(invit);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
