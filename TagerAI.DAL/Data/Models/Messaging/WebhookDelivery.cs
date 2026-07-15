using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Models;

public class WebhookDelivery
{
    public Guid Id { get; set; }

    public string Provider { get; set; } = null!;

    public string BodyHash { get; set; } = null!;

    public string Payload { get; set; } = null!;

    public Guid? ResolvedTenantId { get; set; }

    public string Status { get; set; } = WebhookDeliveryStatuses.Pending;

    public int AttemptCount { get; set; }

    public DateTimeOffset? NextAttemptAt { get; set; }

    public Guid? LeaseId { get; set; }

    public DateTimeOffset? LeaseExpiresAt { get; set; }

    public string? LastError { get; set; }

    public DateTimeOffset ReceivedAt { get; set; }

    public DateTimeOffset? ProcessedAt { get; set; }
}
