using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TagerAI.BLL.DTOs.Account.Auth;
using TagerAI.BLL.Services;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Email
{
    [ApiController]
    [Route("api/auth")]
    public class EmailController : ControllerBase
    {
        private readonly IAuthService _authService;

        public EmailController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpGet("confirm-email")]
        [AllowAnonymous]
        [DisableRateLimiting]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ConfirmEmail(
        [FromQuery] string userId,  
        [FromQuery] string token)
        {
            var result = await _authService.ConfirmEmailAsync(userId, token);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            if (!result.Success)
                return result.Errors.Any(e => e.Type == Errors.NotFoundType)
                    ? NotFound(result)
                    : BadRequest(result);

            return Ok(result);
        }
    }

    }
