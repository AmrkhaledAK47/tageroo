using System.ComponentModel.DataAnnotations;

namespace TagerAI.BLL.DTOs.Catalog;

public class ProductVariantDto
{
    public Guid Id { get; set; }
    
    public Guid ProductId { get; set; }
    
    public string? Sku { get; set; }
    
    public string? Color { get; set; }
    
    public string? Description { get; set; }
    
    public decimal Price { get; set; }
    
    public string Status { get; set; } = null!;
    
    public List<ProductVariantSizeDto> Sizes { get; set; } = new();
}
