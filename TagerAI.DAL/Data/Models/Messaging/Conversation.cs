using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Models;

public class Conversation : ITenantScoped, IHasTimestamps, ISoftDeletable
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid CustomerId { get; set; }

    public Guid ChannelId { get; set; }

    public string ChannelType { get; set; } = ChannelTypes.Instagram;

    public string? InstagramThreadId { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerChannelHandle { get; set; }

    public int UnreadCount { get; set; }

    public string? LastMessagePreview { get; set; }

    public DateTimeOffset? LastMessageAt { get; set; }

    public string Status { get; set; } = ConversationStatuses.Open;

    public Guid? AssignedTo { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Customer Customer { get; set; } = null!;

    public Channel Channel { get; set; } = null!;

    public ApplicationUser? AssignedToUser { get; set; }

    public ICollection<Message> Messages { get; set; } = new HashSet<Message>();

    public ICollection<ConversationTagRelation> TagRelations { get; set; } = new HashSet<ConversationTagRelation>();

    public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
}
