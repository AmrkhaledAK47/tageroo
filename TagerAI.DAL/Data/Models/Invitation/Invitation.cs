using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TagerAI.Common.Constants;

namespace TagerAI.DAL.Data.Models.Invitation
{
    public class Invitation
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid TenantId { get; set; }
        public Tenant Tenant { get; set; } = null!;

        public string Email { get; set; } = null!;

        // Just a string column, not a foreign key/relationship
        public string Role { get; set; } = TenantRoles.Viewer;

        public Guid InvitedByUserId { get; set; }
        public ApplicationUser InvitedByUser { get; set; } = null!;   // ✅ real navigation to the User entity

        public string TokenHash { get; set; } = null!;
        public InvitationStatus Status { get; set; } = InvitationStatus.Pending;

        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AcceptedAt { get; set; }
        public DateTime? RevokedAt { get; set; }

        public Guid? AcceptedByUserId { get; set; }
        public ApplicationUser? AcceptedByUser { get; set; }
    }
    public enum InvitationStatus
    {
        Pending = 0,
        Accepted = 1,
        Expired = 2,
        Revoked = 3
    }
}
