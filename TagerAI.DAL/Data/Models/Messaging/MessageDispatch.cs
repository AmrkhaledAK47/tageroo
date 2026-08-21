using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Models;

public sealed class MessageDispatch : ITenantScoped, IHasTimestamps
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid MessageId { get; set; }
    public string Kind { get; set; } = null!;
    public string? ProviderMessageId { get; set; }
    public string Status { get; set; } = MessageDeliveryStatuses.Pending;
    public int AttemptCount { get; set; }
    public string? LastError { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Message Message { get; set; } = null!;
}


