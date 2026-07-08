using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL;
using TagerAI.BLL.DTOs;
using TagerAI.BLL.DTOs.Invitation;
using TagerAI.BLL.Extensions;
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

        //[HttpPost("Invite")]
        //public async Task<InvitationResult> CreateInvitation(Guid tenantId, Guid invitedByUserId, string email, string role)
        //{
        //    if (!Guid.TryParse(role, out var roleId))
        //        return new InvitationResult { Success = false, Error = "Invalid role." };

        //    return await _invitationsService.CreateInvitationAsync(tenantId, invitedByUserId, email, role);
        //}
        //[Authorize]
        [HttpPost("invite")]
        public async Task<IActionResult> CreateInvitation([FromBody] CreateInvitationRequestDto dto)
        {
            var currentUserId = User.GetUserId();      // from JWT claims, never from body
            var tenantId = User.GetTenantId() ;          // from JWT claims (or route, if tenant-scoped route)

            if (tenantId is not Guid validTenantId)
                return BadRequest(new { error = "No tenant context found." });

            var result = await _invitationsService.CreateInvitationAsync(
                validTenantId, currentUserId, dto.Email, dto.Role);

            if (!result.Success)
                return BadRequest(new { error = result.Error });

            return Ok(new InvitationResult { Success = true, Invitation = result.Invitation! });
        }

        [HttpGet("get/All")]
        public async Task<IActionResult> GetInvitations()
        {
            var tenantId = User.GetTenantId();          // from JWT claims (or route, if tenant-scoped route)
            if (tenantId is not Guid validTenantId)
                return BadRequest(new { error = "No tenant context found." });

            var invintations = await _invitationsService.GetAllInvitByTenantAsync(validTenantId);

            return Ok(invintations.Select(_invitationsService.MapToDto));
        }
    }
}
