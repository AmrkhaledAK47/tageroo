using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Data.Models;

public class TenantMembership : IAuditableEntity, ITenantScoped
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid UserId { get; set; }

    public string Role { get; set; } = TenantRoles.Viewer;

    public string Status { get; set; } = MembershipStatuses.Active;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public ApplicationUser User { get; set; } = null!;
}
