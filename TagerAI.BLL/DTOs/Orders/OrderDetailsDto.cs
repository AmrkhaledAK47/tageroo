namespace TagerAI.BLL.DTOs.Orders;

public class OrderDetailsDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = null!;
    public string CurrentState { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public string? Phone { get; set; }
    public string? ShippingAddress { get; set; }
    public string? City { get; set; }
    public string? SpecialInstructions { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public CustomerDto Customer { get; set; } = null!;
    public List<OrderItemDto> Items { get; set; } = new();
    public List<OrderStatusHistoryDto> StatusHistory { get; set; } = new();
}

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Phone { get; set; }
}

public class OrderItemDto
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = null!;
    public string? VariantLabel { get; set; }
    public string? SizeLabel { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}

public class OrderDetailsDto2
{
    public List<OrderStatusHistoryDto> StatusHistory { get; set; } = new();
    public DateTimeOffset CreatedAt { get; set; }
    public string CurrentState { get; set; } = null!;

}