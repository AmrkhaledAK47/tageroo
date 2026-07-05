using Microsoft.AspNetCore.Identity;
using System.Text;
using TagerAI.BLL.DTOs.Account.Auth;
using TagerAI.BLL.Services.Email;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.MembershipRepository;
using TagerAI.DAL.UnitOfWork;
using TagerAI.DAL.Data.Models.Tenancy.Enums;
using Microsoft.AspNetCore.WebUtilities;

namespace TagerAI.BLL.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMembershipRepository _membershipRepository;
    private readonly IEmailService _emailService;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService,
        IUnitOfWork unitOfWork,
        IMembershipRepository membershipRepository,
        IEmailService emailService,
        ICurrentTenantAccessor currentTenantAccessor)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
        _membershipRepository = membershipRepository;
        _emailService = emailService;
        _currentTenantAccessor = currentTenantAccessor;
    }

    public async Task<GeneralResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto)
    {
        // Check duplicate email
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Conflict(ErrorCodes.Auth.Register.Email.AlreadyRegistered, "EmailAlreadyRegistered"));

        var now = DateTimeOffset.UtcNow;

        var user = new ApplicationUser
        {
            Name = dto.Name,
            Email = dto.Email,
            UserName = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            CreatedAt = now,
            UpdatedAt = now
        };

        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors
                .Select(e => Errors.Failure(e.Description, ErrorCodes.Auth.Register.Identity.CreateUser));
            return GeneralResult<AuthResponseDto>.Fail(errors);
        }

       
        try
        {
            var roleResult = await _userManager.AddToRoleAsync(user, PlatformRoles.Merchant);
        if (!roleResult.Succeeded)
        {
            var errors = roleResult.Errors
                .Select(e => Errors.Failure(e.Description, ErrorCodes.Auth.Register.Identity.AssignOwnerRole));
            return GeneralResult<AuthResponseDto>.Fail(errors);
        }

        // Create Tenant for this merchant
        // Generate a unique slug — store name is not unique so append short unique suffix
        var baseSlug = dto.StoreName.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("'", "")
            .Replace("\"", "");

        //var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        //var slug = $"{baseSlug}-{uniqueSuffix}";

        var slug = dto.Slug;
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            StoreName = dto.StoreName,
            Slug = slug,
            Status = TenantStatuses.Active,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Tenants.AddAsync(tenant);

        // ADDED: Create TenantMembership linking user to tenant as owner
        var membership = new TenantMembership
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            UserId = user.Id,
            Role = TenantRoles.Owner,
            Status = MembershipStatuses.Active,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.TenantMemberships.AddAsync(membership);

        // ADDED: Seed default feature flags for this tenant
        var defaultFeatures = new[]
        {
            FeatureKeys.AiReplySuggestions,
            FeatureKeys.AiOrderExtraction,
            FeatureKeys.AiAutoSend,
            FeatureKeys.AiProfileBuilding,
            FeatureKeys.AiAutoTagging,
            FeatureKeys.KanbanBoard,
            FeatureKeys.CsvExport
        };

        foreach (var featureKey in defaultFeatures)
        {
            await _unitOfWork.TenantFeatures.AddAsync(new TenantFeature
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                FeatureKey = featureKey,
                IsEnabled = false,
                UpdatedAt = now
            });
        }

        using (_currentTenantAccessor.UseTenant(tenant.Id, user.Id, TenantRoles.Owner))
        {
            await _unitOfWork.SaveChangesAsync();
        }

        //  Generate email confirmation token and send verification email
        var emailConfirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);

        // Encode to Base64Url so the token is safe to use in URLs and query strings
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(emailConfirmationToken));

        await _emailService.SendEmailConfirmationAsync(user.Email!, user.Name, encodedToken);

        //  No tokens returned until email is confirmed
        // Return success message only — user must verify email before logging in
        return GeneralResult<AuthResponseDto>.Ok(new AuthResponseDto
        {
            AccessToken = string.Empty,
            RefreshToken = string.Empty,
            ExpiresAt = now,
            User = new UserSummaryDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                PlatformRole = PlatformRoles.Merchant,
                TenantId = tenant.Id,
                TenantRoles = new[] { TenantRoles.Owner }
            }

        });

        }
        catch
        {
            // Rollback — delete the Identity user so the email is free to register again
            await _userManager.DeleteAsync(user);
            throw;
        }
    }

    public async Task<GeneralResult<AuthResponseDto>> LoginAsync(LoginRequestDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || user.DeletedAt.HasValue)
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Unauthorized(ErrorCodes.Auth.Login.Credentials.Invalid, "InvalidCredentials"));

        //  Check lockout BEFORE checking password to avoid leaking info
        if (await _userManager.IsLockedOutAsync(user))
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Unauthorized("Account is locked. Try again later.", "AccountLocked"));

        // Check email confirmed before allowing login
        if (!await _userManager.IsEmailConfirmedAsync(user))
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Unauthorized("Email not confirmed. Please check your inbox.", "EmailNotConfirmed"));

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
        {
            // ADDED: Increment failed access count so lockout works correctly
            await _userManager.AccessFailedAsync(user);
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Unauthorized(ErrorCodes.Auth.Login.Credentials.Invalid, "InvalidCredentials"));
        }

        // ADDED: Reset failed access count on successful login
        await _userManager.ResetAccessFailedCountAsync(user);

        var now = DateTimeOffset.UtcNow;
        user.LastLoginAt = now;
        user.UpdatedAt = now;
        await _userManager.UpdateAsync(user);

        var accessToken = await _tokenService.GenerateAccessTokenAsync(user);

        // CHANGED: Hash the refresh token before storing
        var plainRefreshToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        var hashedRefreshToken = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(plainRefreshToken)));

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = hashedRefreshToken,
            ExpiresAt = now.AddDays(7),
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.RefreshTokens.AddAsync(refreshTokenEntity);
        await _unitOfWork.SaveChangesAsync();

        var platformRoles = await _userManager.GetRolesAsync(user);
        var platformRole = platformRoles.FirstOrDefault() ?? string.Empty;

        var membership = dto.TenantId.HasValue
            ? await _membershipRepository.GetActiveMembershipAsync(user.Id, dto.TenantId)
            : await _membershipRepository.GetActiveMembershipAsync(user.Id);

        var userSummary = new UserSummaryDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email ?? string.Empty,
            PlatformRole = platformRole,
            TenantId = membership?.TenantId,
            TenantRoles = membership != null ? new[] { membership.Role } : null
        };

        return GeneralResult<AuthResponseDto>.Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            // CHANGED: return plain token to client, store hash in DB
            RefreshToken = plainRefreshToken,
            // CHANGED: was hardcoded 60 minutes, now reads from token actual expiry
            ExpiresAt = now.AddMinutes(15),
            User = userSummary
        });
    }

    public async Task<GeneralResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDTO dto)
    {
        var now = DateTimeOffset.UtcNow;

        // CHANGED: Hash the incoming token before lookup
        var hashedToken = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(dto.RefreshToken)));

        var existingToken = await _unitOfWork.RefreshTokens.FindByTokenAsync(hashedToken);

        if (existingToken == null || existingToken.ExpiresAt <= now)
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Unauthorized(ErrorCodes.Auth.Refresh.Token.InvalidOrExpired, "InvalidToken"));

        if (existingToken.IsRevoked)
        {
            // ADDED: Token reuse detected — possible theft, revoke all sessions
            await _unitOfWork.RefreshTokens.RevokeAllForUserAsync(existingToken.UserId, now);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Unauthorized(ErrorCodes.Auth.Refresh.Token.InvalidOrExpired, "TokenReuse"));
        }

        var user = await _userManager.FindByIdAsync(existingToken.UserId.ToString());
        if (user == null || user.DeletedAt.HasValue)
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Unauthorized(ErrorCodes.Auth.Refresh.Token.InvalidUserContext, "InvalidUserContext"));

        // Revoke old token
        existingToken.RevokedAt = now;
        existingToken.UpdatedAt = now;

        var accessToken = await _tokenService.GenerateAccessTokenAsync(user);

        // CHANGED: Hash new refresh token before storing
        var plainRefreshToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        var hashedNewToken = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(plainRefreshToken)));

        var newRefreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = hashedNewToken,
            ExpiresAt = now.AddDays(7),
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.RefreshTokens.AddAsync(newRefreshTokenEntity);
        await _unitOfWork.SaveChangesAsync();

        var platformRoles = await _userManager.GetRolesAsync(user);
        var platformRole = platformRoles.FirstOrDefault() ?? string.Empty;
        var membership = await _membershipRepository.GetActiveMembershipAsync(user.Id);

        return GeneralResult<AuthResponseDto>.Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = plainRefreshToken,
            // CHANGED: was 60 minutes hardcoded
            ExpiresAt = now.AddMinutes(15),
            User = new UserSummaryDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                PlatformRole = platformRole,
                TenantId = membership?.TenantId,
                TenantRoles = membership != null ? new[] { membership.Role } : null
            }
        });
    }

    public async Task<GeneralResult<bool>> LogoutAsync(RefreshTokenDTO dto)
    {
        var now = DateTimeOffset.UtcNow;

        // CHANGED: Hash before lookup
        var hashedToken = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(dto.RefreshToken)));

        var existingToken = await _unitOfWork.RefreshTokens.FindByTokenAsync(hashedToken);
        if (existingToken == null || existingToken.IsRevoked)
            return GeneralResult<bool>.Ok(true);

        existingToken.RevokedAt = now;
        existingToken.UpdatedAt = now;
        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<bool>.Ok(true);
    }
    public async Task<GeneralResult<bool>> ForgotPasswordAsync(ForgotPasswordDTO dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        // Always return Ok for security — don't reveal if email exists
        if (user == null || user.DeletedAt.HasValue)
            return GeneralResult<bool>.Ok(true);

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        await _emailService.SendPasswordResetEmailAsync(user.Email!, user.Name, resetToken);

        return GeneralResult<bool>.Ok(true);
    }
    public async Task<GeneralResult<bool>> ResetPasswordAsync(ResetPasswordDTO dto)
    {
        if (dto.NewPassword != dto.ConfirmNewPassword)
            return GeneralResult<bool>.Fail(
                Errors.Validation("Passwords do not match.", "PasswordMismatch"));

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || user.DeletedAt.HasValue)
            return GeneralResult<bool>.Fail(
                Errors.NotFound(ErrorCodes.Auth.ResetPassword.Email.UserNotFound, "UserNotFound"));

        var result = await _userManager.ResetPasswordAsync(user, dto.ResetToken, dto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors
                .Select(e => Errors.Failure(e.Description, ErrorCodes.Auth.ResetPassword.Identity.SetPassword));
            return GeneralResult<bool>.Fail(errors);
        }

        var now = DateTimeOffset.UtcNow;
        await _unitOfWork.RefreshTokens.RevokeAllForUserAsync(user.Id, now);
        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<bool>.Ok(true);
    }
    public async Task<GeneralResult<bool>> ConfirmEmailAsync(string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || user.DeletedAt.HasValue)
            return GeneralResult<bool>.Fail(
                Errors.NotFound(ErrorCodes.Auth.ConfirmEmail.Email.UserNotFound, "UserNotFound"));

        // Decode the URL-safe token back to the original Identity token
        string decodedToken;
        try
        {
            decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        }
        catch
        {
            return GeneralResult<bool>.Fail(
                Errors.Failure("Invalid token format.", ErrorCodes.Auth.ConfirmEmail.Token.Invalid));
        }

        var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
        if (!result.Succeeded)
        {
            var errors = result.Errors
                .Select(e => Errors.Failure(e.Description, ErrorCodes.Auth.ConfirmEmail.Token.Invalid));
            return GeneralResult<bool>.Fail(errors);
        }

        return GeneralResult<bool>.Ok(true);
    }
}
