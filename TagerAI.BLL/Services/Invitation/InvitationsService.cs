using System.Security.Cryptography;
using System.Text;
using TagerAI.BLL.Services.Email;
using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models.Invitation;
using TagerAI.DAL.Repositories.InvitationRepository;



namespace TagerAI.BLL
{
    public class InvitationsService : IInvitationsService
    {
        private const int ExpiryDays = 7;

        private readonly IInvitationsRepository _invitationRepo;
        private readonly IEmailService _emailService;

        public InvitationsService(IInvitationsRepository invitationRepo, IEmailService emailService)
        {
            _invitationRepo = invitationRepo;
            _emailService = emailService;
        }
        public async Task<InvitationResult> CreateInvitationAsync(Guid tenantId, Guid invitedByUserId, string email, string role)
        {
            email = email.Trim().ToLowerInvariant();

            // 1. Validate role belongs to this tenant (never trust caller blindly)
            if (role == null || role != TenantRoles.Owner || role != TenantRoles.Viewer || role != TenantRoles.Agent)
                return new InvitationResult { Success = false, Error = "Invalid role for this tenant." };

            // 2. Block duplicate pending invites — update existing instead of creating new
            var existing = await _invitationRepo.GetPendingInvitation(tenantId, email);
            if (existing != null)
            {
                // Re-issue: new token, new expiry, same row
                var (newRawToken, newHash) = GenerateToken();
                existing.TokenHash = newHash;
                existing.ExpiresAt = DateTime.UtcNow.AddDays(ExpiryDays);
                //existing.Role = roleId;
                existing.InvitedByUserId = invitedByUserId;

                await _invitationRepo.UpdateInvitation(existing);
                await _emailService.SendEmailForInvitationAsync(email, newRawToken.ToString());

                return new InvitationResult { Success = true, Invitation = existing, RawToken = newRawToken };
            }

            // 3. Create new invitation
            var (rawToken, tokenHash) = GenerateToken();

            var invitation = new Invitation
            {
                TenantId = tenantId,
                Email = email,
                Role = role,
                InvitedByUserId = invitedByUserId,
                TokenHash = tokenHash,
                Status = InvitationStatus.Pending,
                ExpiresAt = DateTime.UtcNow.AddDays(ExpiryDays)
            };

            await _invitationRepo.AddAsync(invitation);
            await _emailService.SendEmailForInvitationAsync(email, rawToken.ToString());

            return new InvitationResult { Success = true, Invitation = invitation, RawToken = rawToken };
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
    }
}
