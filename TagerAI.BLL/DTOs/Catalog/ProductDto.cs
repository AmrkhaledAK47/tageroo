using System.ComponentModel.DataAnnotations;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.BLL.DTOs.Catalog;

public class ProductDto
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public Guid? CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public string? Description { get; set; }

    public decimal BasePrice { get; set; }

    /// <summary>One of ProductStatuses constants: active, inactive, draft</summary>
    public string Status { get; set; } = null!;

    public List<ProductVariantDto> Variants { get; set; } = new();
}

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
}
