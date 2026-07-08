using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TagerAI.BLL.DTOs.Account.Auth;
using TagerAI.BLL.Services;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth-ip-limit")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(GeneralResult<AuthResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(GeneralResult<AuthResponseDto>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(GeneralResult<AuthResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (!result.Success)
            return result.Errors.Any(e => e.Type == Errors.ConflictType)
                ? Conflict(result)
                : BadRequest(result);

        return Created(string.Empty, result);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(GeneralResult<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(GeneralResult<AuthResponseDto>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.Success)
            return Unauthorized(result);

        return Ok(result);
    }

    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(GeneralResult<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(GeneralResult<AuthResponseDto>), StatusCodes.Status401Unauthorized)]
    // Refresh does not need rate limit — it uses a secret token not a password
    [DisableRateLimiting]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDTO dto)
    {
        var result = await _authService.RefreshTokenAsync(dto);
        if (!result.Success)
            return Unauthorized(result);

        return Ok(result);
    }

    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO dto)
    {
        // Always 200 regardless — never reveal if email exists
        var result = await _authService.ForgotPasswordAsync(dto);
        return Ok(result);
    }

   

    [HttpPost("logout")]
    [DisableRateLimiting]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenDTO dto)
    {
        var result = await _authService.LogoutAsync(dto);
        return Ok(result);
    }

   

}
