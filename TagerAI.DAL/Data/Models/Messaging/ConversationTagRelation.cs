using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Models;

public class ConversationTagRelation : ITenantScoped
{
    public Guid ConversationId { get; set; }

    public Guid TenantId { get; set; }

    public Guid TagId { get; set; }

    public string Source { get; set; } = ConversationTagSources.Manual;

    public decimal? AiConfidence { get; set; }

    public DateTimeOffset AppliedAt { get; set; }

    public Conversation Conversation { get; set; } = null!;

    public ConversationTag Tag { get; set; } = null!;

    public Tenant Tenant { get; set; } = null!;
}
