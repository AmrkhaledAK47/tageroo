using System.ComponentModel.DataAnnotations;

namespace TagerAI.BLL.DTOs.Orders;

public class UpdateOrderDto
{
    [StringLength(100, MinimumLength = 3)]
    public string? CustomerName { get; set; }

    [Phone]
    [StringLength(20, MinimumLength = 5)]
    public string? CustomerPhone { get; set; }

    [StringLength(500, MinimumLength = 5)]
    public string? ShippingAddress { get; set; }

    [StringLength(50, MinimumLength = 2)]
    public string? City { get; set; }

    [MaxLength(1000)]
    public string? SpecialInstructions { get; set; }

    [Range(0, 1000000)]
    public decimal? TotalAmount { get; set; }

    [MinLength(1, ErrorMessage = "At least one item is required if updating items.")]
    public List<CreateOrderItemDto>? Items { get; set; }
}
