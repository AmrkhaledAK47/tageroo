namespace TagerAI.BLL.DTOs.Orders;

public class UpdateOrderStatusDto
{
    public string ToStatus { get; set; } = null!;
    public string? Note { get; set; }
}
