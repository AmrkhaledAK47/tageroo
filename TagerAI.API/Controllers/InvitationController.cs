using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL;
using TagerAI.BLL.DTOs;
using TagerAI.BLL.DTOs.Invitation;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services;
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



        //[Authorize(Roles = "owner")]
        //[HttpGet("userinvites")]
        //public async Task<IActionResult> GetInvitationsByEmail([FromQuery] string email)
        //{
        //    var list = await _invitationsService.GetInvitationsAsyncByEmail(email);
        //    return Ok(list);
        //}


        [AllowAnonymous]
        [HttpPost("accept")]
        public async Task<IActionResult> AcceptInvitation([FromBody] AcceptInvitationRequest dto)
        {

            var result = await _invitationsService.AcceptInvitationAsync(dto.Token, dto.Password);
            return Ok(result);
        }


        [Authorize(Roles = "owner")]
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

            return Ok(new InvitationResult { Success = true, Messege = result.Messege!, RawToken = result.RawToken });
        }

        [Authorize(Roles = "owner")]
        [HttpGet("get/All/pending")]
        public async Task<IActionResult> GetPendingInvitations()
        {
            var tenantId = User.GetTenantId();          // from JWT claims (or route, if tenant-scoped route)
            if (tenantId is not Guid validTenantId)
                return BadRequest(new { error = "No tenant context found." });

            var invintations = await _invitationsService.GetAllInvitByTenantAsync(validTenantId, InvitationStatus.Pending);

            return Ok(invintations.Select(_invitationsService.MapToDto));
        }




        [Authorize(Roles = "owner")]
        [HttpGet("get/All/accepted")]
        public async Task<IActionResult> GetAcceptedInvitations()
        {
            var tenantId = User.GetTenantId();          // from JWT claims (or route, if tenant-scoped route)
            if (tenantId is not Guid validTenantId)
                return BadRequest(new { error = "No tenant context found." });

            var invintations = await _invitationsService.GetAllInvitByTenantAsync(validTenantId, InvitationStatus.Accepted);

            return Ok(invintations.Select(_invitationsService.MapToDto));
        }



        [Authorize(Roles = "owner")] 
        [HttpPatch("update/role")]
        public async Task<IActionResult> UpdateMemberRole([FromBody] ManipulateInvitationDTO dto)
        {
            var tenantId = User.GetTenantId();
            if (tenantId is not Guid validTenantId)
                return BadRequest(new { error = "No tenant context found." });

            var result = await _invitationsService.UpdateMemberRoleAsync(validTenantId, dto.email, dto.role);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "owner")]
        [HttpDelete("remove/member/{email}")]
        public async Task<IActionResult> DeleteMember(string email)
        {
            var tenantId = User.GetTenantId();
            if (tenantId is not Guid validTenantId)
                return BadRequest(new { error = "No tenant context found." });

            var result = await _invitationsService.DeleteMemberRoleAsync(validTenantId, email);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
