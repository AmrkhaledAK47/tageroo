namespace TagerAI.BLL.DTOs.Orders;

public class OrderStatusResponseDto
{
    public Guid OrderId { get; set; }
    public string PreviousStatus { get; set; } = null!;
    public string CurrentStatus { get; set; } = null!;
    public DateTimeOffset ChangedAt { get; set; }
    public Guid ChangedBy { get; set; }
}
