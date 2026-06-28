namespace TagerAI.DAL.Data.Models;

public class OrderStatusHistory : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid OrderId { get; set; }

    public string? FromStatus { get; set; }

    public string ToStatus { get; set; } = null!;

    public Guid? ChangedBy { get; set; }

    public bool ChangedByAi { get; set; }

    public string? Note { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Order Order { get; set; } = null!;

    public ApplicationUser? ChangedByUser { get; set; }
}
