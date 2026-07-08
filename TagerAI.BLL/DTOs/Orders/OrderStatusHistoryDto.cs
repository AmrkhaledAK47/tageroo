namespace TagerAI.BLL.DTOs.Orders;

public class OrderStatusHistoryDto
{
    public Guid Id { get; set; }
    public string? FromStatus { get; set; }
    public string ToStatus { get; set; } = null!;
    public Guid? ChangedBy { get; set; }
    public string? ChangedByName { get; set; }
    public bool ChangedByAi { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
