using System.ComponentModel.DataAnnotations;

namespace TagerAI.BLL.DTOs.Orders;

public class CreateOrderDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string CustomerName { get; set; } = null!;

    [Required]
    [Phone]
    [StringLength(20, MinimumLength = 5)]
    public string CustomerPhone { get; set; } = null!;

    [Range(0, 1000000)]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string? ShippingAddress { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string? City { get; set; }

    [MaxLength(1000)]
    public string? SpecialInstructions { get; set; }
    
    [Required]
    [MinLength(1, ErrorMessage = "At least one item is required in the order.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}
