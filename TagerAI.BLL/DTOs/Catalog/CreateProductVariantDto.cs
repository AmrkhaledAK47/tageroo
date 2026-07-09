using System.ComponentModel.DataAnnotations;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.BLL.DTOs.Catalog;

public class CreateProductVariantDto
{
    public Guid ProductId { get; set; }

    public string? Sku { get; set; }

    [Required]
    public string Color { get; set; } = null!;

    public string? Description { get; set; }

    [Required]
    public decimal Price { get; set; }

    /// <summary>One of ProductStatuses constants: active, inactive, draft</summary>
    public string Status { get; set; } = ProductStatuses.Active;
}

public class CreateProductVariantSizeDto
{
    public Guid ProductVariantId { get; set; }

    [Required]
    public string SizeLabel { get; set; } = null!;

    [Required]
    public int StockQuantity { get; set; }
}
