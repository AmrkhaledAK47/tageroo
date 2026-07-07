namespace TagerAI.BLL.DTOs.Orders;

public class OrderSummaryDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = null!;
    public string CurrentState { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
