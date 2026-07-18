using Microsoft.AspNetCore.Identity;
using TagerAI.BLL.DTOs.Account.Auth;
using TagerAI.BLL.DTOs.Tenant;
using TagerAI.BLL.Services;
using TagerAI.BLL.Services.Tenants;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;
using TagerAI.DAL.Repositories.MembershipRepository;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services;

public class TenantService : ITenantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMembershipRepository _membershipRepository;
    private readonly ITokenService _tokenService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;

    public TenantService(
        IUnitOfWork unitOfWork,
        IMembershipRepository membershipRepository,
        ITokenService tokenService,
        UserManager<ApplicationUser> userManager,
        ICurrentTenantAccessor currentTenantAccessor)
    {
        _unitOfWork = unitOfWork;
        _membershipRepository = membershipRepository;
        _tokenService = tokenService;
        _userManager = userManager;
        _currentTenantAccessor = currentTenantAccessor;

    }

    public async Task<GeneralResult<List<TenantSummaryDto>>> GetUserTenantsAsync(Guid userId)
    {
        var memberships = await _membershipRepository.GetAllMembershipsAsync(userId);

        var result = memberships.Select(m => new TenantSummaryDto
        {
            Id = m.TenantId,
            StoreName = m.Tenant.StoreName,
            Slug = m.Tenant.Slug,
            Status = m.Tenant.Status,
            Role = m.Role,
            CreatedAt = m.CreatedAt
        }).ToList();

        return GeneralResult<List<TenantSummaryDto>>.Ok(result);
    }

    public async Task<GeneralResult<AuthResponseDto>> CreateTenantAsync(Guid userId, CreateTenantRequestDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.NotFound("User not found", "UserNotFound"));

        var now = DateTimeOffset.UtcNow;

        // Generate unique slug
        //var baseSlug = dto.StoreName.ToLowerInvariant()
        //    .Replace(" ", "-")
        //    .Replace("'", "")
        //    .Replace("\"", "");
        //var slug = $"{baseSlug}-{Guid.NewGuid().ToString("N")[..6]}";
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

        var membership = new TenantMembership
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            UserId = userId,
            Role = TenantRoles.Owner,
            Status = MembershipStatuses.Active,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.TenantMemberships.AddAsync(membership);

        // Seed default features for new tenant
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

        using (_currentTenantAccessor.UseTenant(tenant.Id, userId, TenantRoles.Owner))
        {
            await _unitOfWork.SaveChangesAsync();
        }

        // Generate new tokens scoped to the new tenant
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user, tenant.Id);
        var plainRefreshToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        var hashedRefreshToken = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(plainRefreshToken)));

        await _unitOfWork.RefreshTokens.AddAsync(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = hashedRefreshToken,
            ExpiresAt = now.AddDays(7),
            CreatedAt = now,
            UpdatedAt = now
        });

        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<AuthResponseDto>.Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = plainRefreshToken,
            ExpiresAt = now.AddMinutes(15),
            User = new UserSummaryDto
            {
                Id = userId,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                PlatformRole = PlatformRoles.Merchant,
                TenantId = tenant.Id,
                TenantRoles = new[] { TenantRoles.Owner }
            }
        });
    }

    public async Task<GeneralResult<AuthResponseDto>> SwitchTenantAsync(Guid userId, Guid tenantId)
    {
        // Verify user actually belongs to this tenant
        var membership = await _membershipRepository.GetActiveMembershipAsync(userId, tenantId);
        if (membership == null)
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.Unauthorized("You do not have access to this store.", "AccessDenied"));

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return GeneralResult<AuthResponseDto>.Fail(
                Errors.NotFound("User not found", "UserNotFound"));

        var now = DateTimeOffset.UtcNow;

        // Generate new tokens scoped to the switched tenant
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user, tenantId);
        var plainRefreshToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        var hashedRefreshToken = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(plainRefreshToken)));

        await _unitOfWork.RefreshTokens.AddAsync(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = hashedRefreshToken,
            ExpiresAt = now.AddDays(7),
            CreatedAt = now,
            UpdatedAt = now
        });

        await _unitOfWork.SaveChangesAsync();

        return GeneralResult<AuthResponseDto>.Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = plainRefreshToken,
            ExpiresAt = now.AddMinutes(15),
            User = new UserSummaryDto
            {
                Id = userId,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                PlatformRole = PlatformRoles.Merchant,
                TenantId = tenantId,
                TenantRoles = new[] { membership.Role }
            }
        });
    }

    public async Task AddUserToTenantAsync(Guid userId, Guid tenantId, string Role)
    {
        var now = DateTimeOffset.UtcNow;

        var membership = new TenantMembership
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            UserId = userId,
            Role = Role,
            Status = MembershipStatuses.Active,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.TenantMemberships.AddAsync(membership);
        await _unitOfWork.SaveChangesAsync();
    }


    public async Task<Tenant> GetTenantByIdAsync(Guid tenantId)
    {
        return await _membershipRepository.GetTenantByIdAsync(tenantId);
    }
}
