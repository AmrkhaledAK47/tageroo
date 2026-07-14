namespace TagerAI.BLL.DTOs.Catalog;

public class VariantImageDto(string url, bool isPrimary, int sortOrder)
{
    public string Url { get; init; } = url;
    public bool IsPrimary { get; init; } = isPrimary;
    public int SortOrder { get; init; } = sortOrder;
}

public class CreateVariantRequest
{
    public string? Sku { get; init; }
    public required string Color { get; init; }
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int LowStockThreshold { get; init; } = 5;
    public List<VariantImageDto> Images { get; init; } = new();
    public List<SizeStockRequest> SizeStocks { get; init; } = new();
}

public class UpdateVariantRequest
{
    public string? Sku { get; init; }
    public required string Color { get; init; }
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int LowStockThreshold { get; init; }
    public List<VariantImageDto> Images { get; init; } = new();
}

public class ChangeVariantStatusRequest
{
    public required string Status { get; init; }
}

public class VariantResponse
{
    public Guid Id { get; init; }
    public string? Sku { get; init; }
    public string Color { get; init; } = null!;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public string Status { get; init; } = null!;
    public int LowStockThreshold { get; init; }
    public List<VariantImageDto> Images { get; init; } = new();
    public List<SizeStockResponse> SizeStocks { get; init; } = new();
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}
