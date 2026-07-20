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


        [Authorize]
        [HttpPost("invite")]
        public async Task<IActionResult> CreateInvitation([FromBody] CreateInvitationRequestDto dto)
        {
            var currentUserId = User.GetUserId();      // from JWT claims, never from body
            if (!TryGetTenantOwnerContext(out var validTenantId, out var errorResult))
                return errorResult!;

            var result = await _invitationsService.CreateInvitationAsync(
                validTenantId, currentUserId, dto.Email, dto.Role);

            if (!result.Success)
                return BadRequest(new { error = result.Error });

            return Ok(new InvitationResult { Success = true, Messege = result.Messege!, RawToken = result.RawToken });
        }

        [Authorize]
        [HttpGet("get/All/pending")]
        public async Task<IActionResult> GetPendingInvitations()
        {
            if (!TryGetTenantOwnerContext(out var validTenantId, out var errorResult))
                return errorResult!;

            var invintations = await _invitationsService.GetAllInvitByTenantAsync(validTenantId, InvitationStatus.Pending);

            return Ok(invintations.Select(_invitationsService.MapToDto));
        }




        [Authorize]
        [HttpGet("get/All/accepted")]
        public async Task<IActionResult> GetAcceptedInvitations()
        {
            if (!TryGetTenantOwnerContext(out var validTenantId, out var errorResult))
                return errorResult!;

            var invintations = await _invitationsService.GetAllInvitByTenantAsync(validTenantId, InvitationStatus.Accepted);

            return Ok(invintations.Select(_invitationsService.MapToDto));
        }



        [Authorize] 
        [HttpPatch("update/role")]
        public async Task<IActionResult> UpdateMemberRole([FromBody] ManipulateInvitationDTO dto)
        {
            if (!TryGetTenantOwnerContext(out var validTenantId, out var errorResult))
                return errorResult!;

            var result = await _invitationsService.UpdateMemberRoleAsync(validTenantId, dto.email, dto.role);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize]
        [HttpDelete("remove/member/{email}")]
        public async Task<IActionResult> DeleteMember(string email)
        {
            if (!TryGetTenantOwnerContext(out var validTenantId, out var errorResult))
                return errorResult!;

            var result = await _invitationsService.DeleteMemberRoleAsync(validTenantId, email);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        private bool TryGetTenantOwnerContext(out Guid tenantId, out IActionResult? errorResult)
        {
            tenantId = default;
            errorResult = null;

            var userTenantId = User.GetTenantId();
            if (userTenantId is not Guid validTenantId)
            {
                errorResult = BadRequest(new { error = "No tenant context found." });
                return false;
            }

            if (!User.IsOwner())
            {
                errorResult = StatusCode(
                    StatusCodes.Status403Forbidden,
                    new { error = "Only the tenant owner can access invitation APIs." });
                return false;
            }

            tenantId = validTenantId;
            return true;
        }
    }
}
