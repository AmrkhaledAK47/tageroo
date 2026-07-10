using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Security.Cryptography;
using System.Text;
using TagerAI.BLL.DTOs;
using TagerAI.BLL.Services.Email;
using TagerAI.BLL.Services.Invitation;
using TagerAI.BLL.Services.Tenants;
using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Invitation;
using TagerAI.DAL.Repositories.InvitationRepository;
using TagerAI.DAL.Repositories.MembershipRepository;
using TagerAI.DAL.UnitOfWork;



namespace TagerAI.BLL
{
    public class InvitationsService : IInvitationsService
    {
        private const int ExpiryDays = 7;

        private readonly IInvitationsRepository _invitationRepo;
        private readonly IEmailService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMembershipRepository _membershipRepository;
        private readonly ITenantService _tenantService;
        private readonly IUnitOfWork _unitOfWork;


        public InvitationsService(IInvitationsRepository invitationRepo, IEmailService emailService, 
            IMembershipRepository membershipRepository ,
            UserManager<ApplicationUser> userManager, ITenantService tenantService, IUnitOfWork unitOfWork)
        {
            _invitationRepo = invitationRepo;
            _emailService = emailService;
            _userManager = userManager;
            _membershipRepository = membershipRepository;
            _tenantService = tenantService;
            _unitOfWork = unitOfWork;
        }
        public async  Task<InvitationResult> CreateInvitationAsync(Guid tenantId, Guid invitedByUserId, string email, string role)
        {
            // 1. Confirm inviter belongs to this tenant AND has permission to invite
            var getMembership = await _membershipRepository.GetActiveMembershipAsync(invitedByUserId, tenantId);

            if (getMembership == null)
                return new InvitationResult { Success = false, Error = "You do not belong to this tenant." };

            if (getMembership.Role != TenantRoles.Owner)
                return new InvitationResult { Success = false, Error = "Only the tenant owner can send invitations." };


            if(role == null || (role != "agent" && role != "viewer"))
                return new InvitationResult { Success = false, Error = "Enter Valid Role" };


            // 3. Validate email
            //if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            //    return new InvitationResult { Success = false, Error = "Invalid email address." };

            email = email.Trim().ToLowerInvariant();

            // 4. Reject if already a member of this tenant
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                var alreadyMember = await _membershipRepository.GetActiveMembershipAsync(existingUser.Id, tenantId);
                if (alreadyMember != null)
                    return new InvitationResult { Success = false, Error = "This user is already a member of this tenant." };
            }

            // 5. Reject duplicate pending invite
            var existingInvite = await _invitationRepo.GetPendingByEmailAsync(tenantId, email);
            if (existingInvite != null)
                return new InvitationResult { Success = false, Error = "A pending invitation already exists for this email." };

            // 6. Create invitation
            var (rawToken, tokenHash) = GenerateToken();

            var invitation = new Invitation
            {
                TenantId = tenantId,
                Email = email,
                Role = role,
                InvitedByUserId = invitedByUserId,
                TokenHash = tokenHash,
                Status = InvitationStatus.Pending,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            await _invitationRepo.AddAsync(invitation);
            await _emailService.SendEmailForInvitationAsync(email, rawToken);

            return new InvitationResult { Success = true, Messege = "Invitation is sent !", RawToken = rawToken };
        }
        
        
        
        private static (string rawToken, string tokenHash) GenerateToken()
        {
            var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
                .Replace("+", "-").Replace("/", "_").TrimEnd('=');
            var hash = HashToken(raw);
            return (raw, hash);
        }

        private static string HashToken(string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes);
        }

        public async Task<List<Invitation>> GetAllInvitByTenantAsync(Guid tenantId, InvitationStatus? status = null)
        {
            return await _invitationRepo.GetAllByTenantAsync(tenantId, status);
        }
        public  InvitationResponseDto MapToDto(Invitation i) => new()
        {
            Id = i.Id,
            Email = i.Email,
            Role = i.Role,
            Status = i.Status.ToString(),
            ExpiresAt = i.ExpiresAt,
            CreatedAt = i.CreatedAt

        };


        public async Task<AcceptInvitationResult> AcceptInvitationAsync(string rawToken, string? password)
        {
            bool UserIsExistedBefore = false;


            var tokenHash = HashToken(rawToken);
            var invitation = await _invitationRepo.GetByTokenHashAsync(tokenHash);

            if (invitation == null)
                return new AcceptInvitationResult { Success = false, Error = "Invalid invitation link." };

            if (invitation.Status != InvitationStatus.Pending)
                return new AcceptInvitationResult { Success = false, Error = "This invitation is no longer valid." };

            if (invitation.ExpiresAt < DateTime.UtcNow)
            {
                invitation.Status = InvitationStatus.Expired;
                await _invitationRepo.UpdateInvitation(invitation);
                await _unitOfWork.SaveChangesAsync();
                return new AcceptInvitationResult { Success = false, Error = "This invitation has expired." };
            }

            var existingUser = await _userManager.FindByEmailAsync(invitation.Email);

            ApplicationUser user;
            if (existingUser != null)
            {
                user = existingUser;
                UserIsExistedBefore = true;
            }
            else
            {
                

                if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                    return new AcceptInvitationResult { Success = false, Error = "Password is required (min 8 characters).", UserIsExisted = UserIsExistedBefore };

                user = new ApplicationUser
                {
                    Email = invitation.Email,
                    UserName = invitation.Email,
                    Name = invitation.Email.Split('@')[0],
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await _userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    return new AcceptInvitationResult { Success = false, Error = $"Failed to create account: {errors}", UserIsExisted = UserIsExistedBefore };
                }
            }

            await _tenantService.AddUserToTenantAsync(user.Id, invitation.TenantId, invitation.Role);

            invitation.Status = InvitationStatus.Accepted;
            invitation.AcceptedAt = DateTime.UtcNow;
            invitation.AcceptedByUserId = user.Id;
            await _invitationRepo.UpdateInvitation(invitation);

            await _unitOfWork.SaveChangesAsync();

            return new AcceptInvitationResult { Success = true, User = user, UserIsExisted = UserIsExistedBefore };
        }



    }
}
