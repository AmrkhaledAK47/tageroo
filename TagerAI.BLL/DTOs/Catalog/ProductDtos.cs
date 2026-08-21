namespace TagerAI.BLL.DTOs.Catalog;

public class CreateProductRequest
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public decimal BasePrice { get; init; }
    public Guid? CategoryId { get; init; }
    public string Status { get; init; } = "draft";
    public List<CreateVariantRequest> Variants { get; init; } = new();
}

public class UpdateProductRequest
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public decimal BasePrice { get; init; }
    public Guid? CategoryId { get; init; }
    public required string Status { get; init; }
}

public class ProductListItemResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public decimal BasePrice { get; init; }
    public string Status { get; init; } = null!;
    public string? CategoryName { get; init; }
    public string? PrimaryImageUrl { get; init; }
    public bool IsShareable { get; init; }
    public string? ShareErrorCode { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

public class ProductDetailResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public decimal BasePrice { get; init; }
    public string Status { get; init; } = null!;
    public Guid? CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public List<VariantResponse> Variants { get; init; } = new();
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}
