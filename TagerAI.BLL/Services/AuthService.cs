using Microsoft.AspNetCore.Identity;
using TagerAI.Common.Constants;
using TagerAI.Common.DTOs.Auth;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.MembershipRepository;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMembershipRepository _membershipRepository;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService,
        IUnitOfWork unitOfWork,
        IMembershipRepository membershipRepository)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
        _membershipRepository = membershipRepository;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        // Check for duplicate email
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            throw new ArgumentException(ErrorCodes.Auth.Register.Email.AlreadyRegistered, nameof(dto.Email));
        }

        // Create new ApplicationUser
        var user = new ApplicationUser
        {
            Name = dto.Name,
            Email = dto.Email,
            UserName = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Create user with password
        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException(
                $"{ErrorCodes.Auth.Register.Identity.CreateUser}: {errors}");
        }

        // Assign Merchant role
        var roleResult = await _userManager.AddToRoleAsync(user, PlatformRoles.Merchant);
        if (!roleResult.Succeeded)
        {
            var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException(
                $"{ErrorCodes.Auth.Register.Identity.AssignOwnerRole}: {errors}");
        }

        // Generate access token
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user);

        // Generate and persist refresh token
        var refreshToken = Guid.NewGuid().ToString("N");
        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(7),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _unitOfWork.RefreshTokens.AddAsync(refreshTokenEntity);
        await _unitOfWork.SaveChangesAsync();

        // Build response
        var userSummary = new UserSummaryDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email ?? string.Empty,
            PlatformRole = PlatformRoles.Merchant,
            TenantId = null,
            TenantRoles = null
        };

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            User = userSummary
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        // Find user by email
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || user.DeletedAt.HasValue)
        {
            throw new UnauthorizedAccessException(ErrorCodes.Auth.Login.Credentials.Invalid);
        }

        // Check password
        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
        {
            throw new UnauthorizedAccessException(ErrorCodes.Auth.Login.Credentials.Invalid);
        }

        // Check if user is locked out
        if (await _userManager.IsLockedOutAsync(user))
        {
            throw new UnauthorizedAccessException(
                $"{ErrorCodes.Auth.Login.Credentials.Invalid}: User account is locked");
        }

        // Update last login and modified date
        user.LastLoginAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        // Generate access token
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user);

        // Generate and persist refresh token
        var refreshToken = Guid.NewGuid().ToString("N");
        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(7),
            CreatedAt = DateTimeOffset.UtcNow
        };

       

        await _unitOfWork.RefreshTokens.AddAsync(refreshTokenEntity);
        await _unitOfWork.SaveChangesAsync();

        // Get platform roles
        var platformRoles = await _userManager.GetRolesAsync(user);
        var platformRole = platformRoles.FirstOrDefault() ?? string.Empty;

        // Get membership info if available
        TenantMembership? membership = null;
        if (dto.TenantId.HasValue)
        {
            membership = await _membershipRepository.GetActiveMembershipAsync(user.Id, dto.TenantId);
        }
        else
        {
            membership = await _membershipRepository.GetActiveMembershipAsync(user.Id);
        }

        // Build response
        var userSummary = new UserSummaryDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email ?? string.Empty,
            PlatformRole = platformRole,
            TenantId = membership?.TenantId,
            TenantRoles = membership != null ? new[] { membership.Role } : null
        };

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            User = userSummary
        };
    }
}
