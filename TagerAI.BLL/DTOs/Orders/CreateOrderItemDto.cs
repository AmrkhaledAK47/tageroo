namespace TagerAI.BLL.DTOs.Orders;

public class CreateOrderItemDto
{
    public string ProductName { get; set; } = null!;
    public string? VariantLabel { get; set; }
    public string? SizeLabel { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public Guid? ProductVariantSizeStockId { get; set; }
}
