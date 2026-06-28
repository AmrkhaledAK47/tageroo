using TagerAI.DAL.Data.Models.Orders.Enums;

namespace TagerAI.DAL.Data.Models;

public class Order : IAuditableEntity, ITenantScoped
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid CustomerId { get; set; }

    public Guid? ConversationId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public string CurrentState { get; set; } = OrderStates.Received;

    public decimal TotalAmount { get; set; }

    public string? Phone { get; set; }

    public string? ShippingAddress { get; set; }

    public string? City { get; set; }

    public string? SpecialInstructions { get; set; }

    public string SourceType { get; set; } = OrderSourceTypes.Manual;

    public bool ConfirmedByAi { get; set; }

    public Guid? AssignedTo { get; set; }

    public bool ConfirmationSent { get; set; }

    public DateTimeOffset? ConfirmationSentAt { get; set; }

    public DateTimeOffset? ExportedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Customer Customer { get; set; } = null!;

    public Conversation? Conversation { get; set; }

    public ApplicationUser? AssignedToUser { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new HashSet<OrderStatusHistory>();
}
