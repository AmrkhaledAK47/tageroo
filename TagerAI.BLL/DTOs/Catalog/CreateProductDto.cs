using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.BLL.DTOs.Catalog;

public class CreateProductDto
{
    public string Name { get; set; } = null!;

    public Guid? CategoryId { get; set; }

    public string? Description { get; set; }

    public decimal BasePrice { get; set; }

    /// <summary>One of ProductStatuses constants: active, inactive, draft</summary>
    public string Status { get; set; } = ProductStatuses.Active;
}
