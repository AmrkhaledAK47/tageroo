using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Models;

public class ChannelActionDelivery : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid ChannelId { get; set; }

    public Guid ConversationId { get; set; }

    public string Provider { get; set; } = null!;

    public string ActionType { get; set; } = null!;

    public string? RecipientExternalId { get; set; }

    public string Status { get; set; } = ChannelActionDeliveryStatuses.Pending;

    public int AttemptCount { get; set; }

    public DateTimeOffset? NextAttemptAt { get; set; }

    public Guid? LeaseId { get; set; }

    public DateTimeOffset? LeaseExpiresAt { get; set; }

    public string? LastError { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ProcessedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Channel Channel { get; set; } = null!;

    public Conversation Conversation { get; set; } = null!;
}
