using System.ComponentModel.DataAnnotations;

namespace TagerAI.BLL.DTOs.Orders;

public class CreateOrderDto
{
    public string CustomerName { get; set; } = null!;

    public string CustomerPhone { get; set; } = null!;

    public string? ShippingAddress { get; set; }

    public string? City { get; set; }

    public string? SpecialInstructions { get; set; }
    //[EmailAddress]
    //public required string Email { get; set; }

    public List<CreateOrderItemDto> Items { get; set; } = new();
}
