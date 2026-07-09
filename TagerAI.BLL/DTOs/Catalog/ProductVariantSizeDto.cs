using System.ComponentModel.DataAnnotations;

namespace TagerAI.BLL.DTOs.Catalog;

public class ProductVariantSizeDto
{
    public Guid Id { get; set; }
    
    public Guid ProductVariantId { get; set; }
    
    public string SizeLabel { get; set; } = null!;
    
    public int StockQuantity { get; set; }
}
