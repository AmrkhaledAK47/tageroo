using System.ComponentModel.DataAnnotations;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.BLL.DTOs.Catalog;

public class CreateProductDto
{
    [Required]
    public string Name { get; set; } = null!;

    public Guid? CategoryId { get; set; }

    public string? Description { get; set; }

    [Required]
    public decimal BasePrice { get; set; }

    /// <summary>One of ProductStatuses constants: active, inactive, draft</summary>
    public string Status { get; set; } = ProductStatuses.Active;
}
