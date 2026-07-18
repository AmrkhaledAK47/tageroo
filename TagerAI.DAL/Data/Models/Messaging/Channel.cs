using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Models;

public class Channel : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string Type { get; set; } = ChannelTypes.Instagram;

    public string ExternalAccountId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string AccessToken { get; set; } = null!;

    public string? RefreshToken { get; set; }

    public DateTimeOffset? TokenExpiresAt { get; set; }

    public string Status { get; set; } = ChannelStatuses.Connected;

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public ICollection<Conversation> Conversations { get; set; } = new HashSet<Conversation>();
}
