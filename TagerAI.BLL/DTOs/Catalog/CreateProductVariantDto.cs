using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.BLL.DTOs.Catalog;

public class CreateProductVariantDto
{
    public Guid ProductId { get; set; }

    public string? Sku { get; set; }

    public string Color { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    /// <summary>One of ProductStatuses constants: active, inactive, draft</summary>
    public string Status { get; set; } = ProductStatuses.Active;
}

public class CreateProductVariantSizeDto
{
    public Guid ProductVariantId { get; set; }

    public string SizeLabel { get; set; } = null!;

    public int StockQuantity { get; set; }
}
