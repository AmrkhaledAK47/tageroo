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

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Conversation Conversation { get; set; } = null!;

    public Customer Customer { get; set; } = null!;
}
