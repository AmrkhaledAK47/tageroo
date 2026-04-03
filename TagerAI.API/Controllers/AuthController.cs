using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.DTOs.Account;
using TagerAI.BLL.Managers.Account;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAccountManager _accountManager;

    public AuthController(IAccountManager accountManager)
    {
        _accountManager = accountManager;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDTO dto, CancellationToken cancellationToken)
    {
        var result = await _accountManager.RegisterAsync(dto, cancellationToken);
        if (!result.Success)
        {
            return MapFailure(result);
        }

        return Created(string.Empty, result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto, CancellationToken cancellationToken)
    {
        var result = await _accountManager.LoginAsync(dto, cancellationToken);
        return result.Success ? Ok(result) : MapFailure(result);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDTO dto, CancellationToken cancellationToken)
    {
        var result = await _accountManager.RefreshTokenAsync(dto, cancellationToken);
        return result.Success ? Ok(result) : MapFailure(result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenDTO dto, CancellationToken cancellationToken)
    {
        var result = await _accountManager.LogoutAsync(dto.RefreshToken, cancellationToken);
        return result.Success ? Ok(result) : MapFailure(result);
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO dto, CancellationToken cancellationToken)
    {
        var result = await _accountManager.ForgotPasswordAsync(dto, cancellationToken);
        return result.Success ? Ok(result) : MapFailure(result);
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto, CancellationToken cancellationToken)
    {
        var result = await _accountManager.ResetPasswordAsync(dto, cancellationToken);
        return result.Success ? Ok(result) : MapFailure(result);
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(GeneralResult<bool>.Fail(
                Errors.Unauthorized(
                    "Invalid token subject.",
                    ErrorCodes.Auth.Profile.Token.InvalidSubject)));
        }

        var result = await _accountManager.GetProfileAsync(userId, cancellationToken);
        return result.Success ? Ok(result) : MapFailure(result);
    }

    private IActionResult MapFailure<T>(GeneralResult<T> result)
    {
        var hasValidation = result.Errors.Any(error => error.Type == Errors.ValidationType);
        if (hasValidation)
        {
            return BadRequest(result);
        }

        var hasUnauthorized = result.Errors.Any(error => error.Type == Errors.UnauthorizedType);
        if (hasUnauthorized)
        {
            return Unauthorized(result);
        }

        var hasConflict = result.Errors.Any(error => error.Type == Errors.ConflictType);
        if (hasConflict)
        {
            return Conflict(result);
        }

        var hasNotFound = result.Errors.Any(error => error.Type == Errors.NotFoundType);
        if (hasNotFound)
        {
            return NotFound(result);
        }

        return BadRequest(result);
    }
}
