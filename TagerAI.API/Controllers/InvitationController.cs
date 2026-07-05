using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL;
using TagerAI.DAL.Data.Models.Invitation;

namespace TagerAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvitationController : ControllerBase
    {
        private readonly IInvitationsService _invitationsService;

        public InvitationController(IInvitationsService invitationsService)
        {
            _invitationsService = invitationsService;
        }

        [HttpPost("Invite")]
        public async Task<InvitationResult> CreateInvitation(Guid tenantId, Guid invitedByUserId, string email, string role)
        {
            if (!Guid.TryParse(role, out var roleId))
                return new InvitationResult { Success = false, Error = "Invalid role." };

            return await _invitationsService.CreateInvitationAsync(tenantId, invitedByUserId, email, role);
        }

        [HttpGet("get/All")]
        public async Task<List<Invitation>> GetInvitations(Guid tenantId, InvitationStatus? status = null)
        {
            return await _invitationsService.GetAllInvitByTenantAsync(tenantId, status);
        }


    }
}
