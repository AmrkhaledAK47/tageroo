using System;
using TagerAI.DAL.Data.Models.Messaging;

namespace TagerAI.DAL.Data.Models;

public class OrderDraft : IAuditableEntity, ITenantScoped
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid ConversationId { get; set; }

    public Guid CustomerId { get; set; }

    /// <summary>
    /// Stored as JSON string (mapping to JSONB if PostgreSQL is used)
    /// </summary>
    public string Items { get; set; } = "[]";

    /// <summary>
    /// Indicates the origin of this draft: 'manual' (merchant-created) or 'ai_extracted' (created by OrderAgent).
    /// Defaults to 'manual' so all pre-existing rows remain behaviorally unchanged.
    /// </summary>
    public string Source { get; set; } = "manual";

    /// <summary>
    /// JSONB blob written by the AI guardrail service. Contains per-field confidence scores,
    /// missing fields, and overall confidence. NULL for all manually created drafts.
    /// </summary>
    public string? AiMeta { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Conversation Conversation { get; set; } = null!;

    public Customer Customer { get; set; } = null!;
}
