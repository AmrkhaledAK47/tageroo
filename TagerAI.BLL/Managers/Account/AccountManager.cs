using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TagerAI.BLL.DTOs.Account;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Managers.Account;

public class AccountManager : IAccountManager
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AccountManager> _logger;

    public AccountManager(
        UserManager<ApplicationUser> userManager,
        IUnitOfWork unitOfWork,
        IConfiguration configuration,
        ILogger<AccountManager> logger)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<GeneralResult<AuthResultDTO>> RegisterAsync(RegisterDTO dto, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser is not null)
        {
            return GeneralResult<AuthResultDTO>.Fail(
                Errors.Conflict(
                    "Email is already registered.",
                    ErrorCodes.Auth.Register.Email.AlreadyRegistered));
        }

        var tenant = new Tenant
        {
            Name = dto.TenantName,
            Plan = "starter"
        };

        await _unitOfWork.Tenants.AddAsync(tenant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            DisplayName = dto.DisplayName,
            TenantId = tenant.Id,
            IsActive = true
        };

        var createUserResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createUserResult.Succeeded)
        {
            return GeneralResult<AuthResultDTO>.Fail(
                MapIdentityErrors(createUserResult.Errors, ErrorCodes.Auth.Register.Identity.CreateUser));
        }

        var addRoleResult = await _userManager.AddToRoleAsync(user, TenantRoles.Owner);
        if (!addRoleResult.Succeeded)
        {
            return GeneralResult<AuthResultDTO>.Fail(
                MapIdentityErrors(addRoleResult.Errors, ErrorCodes.Auth.Register.Identity.AssignOwnerRole));
        }

        var authResult = await BuildAuthResultAsync(user, cancellationToken);

        return GeneralResult<AuthResultDTO>.Ok(authResult);
    }

    public async Task<GeneralResult<AuthResultDTO>> RefreshTokenAsync(RefreshTokenDTO dto, CancellationToken cancellationToken = default)
    {
        var refreshToken = await _unitOfWork.RefreshTokens.FindByTokenAsync(dto.RefreshToken, cancellationToken);
        if (refreshToken is null || refreshToken.IsRevoked || refreshToken.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            return GeneralResult<AuthResultDTO>.Fail(
                Errors.Unauthorized(
                    "Invalid or expired refresh token.",
                    ErrorCodes.Auth.Refresh.Token.InvalidOrExpired));
        }

        var user = await _userManager.FindByIdAsync(refreshToken.UserId.ToString());
        if (user is null || !user.IsActive)
        {
            return GeneralResult<AuthResultDTO>.Fail(
                Errors.Unauthorized(
                    "Invalid refresh token user context.",
                    ErrorCodes.Auth.Refresh.Token.InvalidUserContext));
        }

        var revokedAt = DateTimeOffset.UtcNow;
        refreshToken.RevokedAt = revokedAt;
        refreshToken.UpdatedAt = revokedAt;
        _unitOfWork.RefreshTokens.Update(refreshToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var authResult = await BuildAuthResultAsync(user, cancellationToken);
        return GeneralResult<AuthResultDTO>.Ok(authResult);
    }

    public async Task<GeneralResult<bool>> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return GeneralResult<bool>.Fail(
                Errors.Validation(
                    "Refresh token is required.",
                    ErrorCodes.Auth.Logout.RefreshToken.Required));
        }

        var storedToken = await _unitOfWork.RefreshTokens.FindByTokenAsync(refreshToken, cancellationToken);
        if (storedToken is null)
        {
            return GeneralResult<bool>.Fail(
                Errors.NotFound(
                    "Refresh token not found.",
                    ErrorCodes.Auth.Logout.RefreshToken.NotFound));
        }

        if (!storedToken.IsRevoked)
        {
            var revokedAt = DateTimeOffset.UtcNow;
            storedToken.RevokedAt = revokedAt;
            storedToken.UpdatedAt = revokedAt;
            _unitOfWork.RefreshTokens.Update(storedToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<bool>> ForgotPasswordAsync(ForgotPasswordDTO dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return GeneralResult<bool>.Fail(
                Errors.Validation(
                    "Email is required.",
                    ErrorCodes.Auth.ForgotPassword.Email.Required));
        }

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null)
        {
            return GeneralResult<bool>.Ok(true);
        }

        var resetToken = GenerateSecureToken();
        await SendPasswordResetEmailStubAsync(user, resetToken, cancellationToken);

        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<bool>> ResetPasswordAsync(ResetPasswordDTO dto, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null)
        {
            return GeneralResult<bool>.Fail(
                Errors.NotFound(
                    "User not found.",
                    ErrorCodes.Auth.ResetPassword.Email.UserNotFound));
        }

        if (string.IsNullOrWhiteSpace(dto.ResetToken))
        {
            return GeneralResult<bool>.Fail(
                Errors.Validation(
                    "Reset token is required.",
                    ErrorCodes.Auth.ResetPassword.Token.Required));
        }

        var removePasswordResult = await _userManager.RemovePasswordAsync(user);
        if (!removePasswordResult.Succeeded)
        {
            return GeneralResult<bool>.Fail(
                MapIdentityErrors(removePasswordResult.Errors, ErrorCodes.Auth.ResetPassword.Identity.RemovePassword));
        }

        var resetResult = await _userManager.AddPasswordAsync(user, dto.NewPassword);
        if (!resetResult.Succeeded)
        {
            return GeneralResult<bool>.Fail(
                MapIdentityErrors(resetResult.Errors, ErrorCodes.Auth.ResetPassword.Identity.SetPassword));
        }

        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<UserProfileDTO>> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
        {
            return GeneralResult<UserProfileDTO>.Fail(Errors.NotFound("User profile not found."));
        }

        var roles = await _userManager.GetRolesAsync(user);

        var profile = new UserProfileDTO
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            TenantId = user.TenantId,
            Roles = [.. roles]
        };

        return GeneralResult<UserProfileDTO>.Ok(profile);
    }

    public async Task<GeneralResult<AuthResultDTO>> LoginAsync(LoginDTO dto, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null)
        {
            return GeneralResult<AuthResultDTO>.Fail(
                Errors.Unauthorized(
                    "Invalid credentials.",
                    ErrorCodes.Auth.Login.Credentials.Invalid));
        }

        var validPassword = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!validPassword)
        {
            return GeneralResult<AuthResultDTO>.Fail(
                Errors.Unauthorized(
                    "Invalid credentials.",
                    ErrorCodes.Auth.Login.Credentials.Invalid));
        }

        var authResult = await BuildAuthResultAsync(user, cancellationToken);

        return GeneralResult<AuthResultDTO>.Ok(authResult);
    }

    private async Task<AuthResultDTO> BuildAuthResultAsync(AppUser user, CancellationToken cancellationToken)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(GetAccessTokenExpiryMinutes());

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new("tenantId", user.TenantId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetJwtSecretKey()));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwtToken = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        var refreshTokenValue = GenerateSecureToken();
        var refreshExpiry = DateTimeOffset.UtcNow.AddDays(GetRefreshTokenExpiryDays());

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = refreshExpiry
        };

        await _unitOfWork.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResultDTO
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresAt = expiresAt,
            User = new UserProfileDTO
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                DisplayName = user.DisplayName,
                Roles = [.. roles],
                TenantId = user.TenantId
            }
        };
    }

    private string GetJwtSecretKey()
    {
        var secret = _configuration["JwtSettings:SecretKey"];
        if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
        {
            throw new InvalidOperationException("JwtSettings:SecretKey must be configured with at least 32 characters.");
        }

        return secret;
    }

    private int GetAccessTokenExpiryMinutes()
    {
        return int.TryParse(_configuration["JwtSettings:AccessTokenExpiryMinutes"], out var value) && value > 0
            ? value
            : 15;
    }

    private int GetRefreshTokenExpiryDays()
    {
        return int.TryParse(_configuration["JwtSettings:RefreshTokenExpiryDays"], out var value) && value > 0
            ? value
            : 7;
    }

    private static string GenerateSecureToken()
    {
        Span<byte> bytes = stackalloc byte[32];
        RandomNumberGenerator.Fill(bytes);
        return Base64UrlEncoder.Encode(bytes.ToArray());
    }

    private Task SendPasswordResetEmailStubAsync(AppUser user, string resetToken, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Password reset email stub: UserId={UserId}, Email={Email}, ResetToken={ResetToken}",
            user.Id,
            user.Email,
            resetToken);

        return Task.CompletedTask;
    }

    private static IEnumerable<Error> MapIdentityErrors(IEnumerable<IdentityError> identityErrors, string codePrefix)
    {
        return identityErrors.Select(identityError =>
            Errors.Validation(
                identityError.Description,
                $"{codePrefix}.{identityError.Code}"));
    }
}
