namespace TagerAI.BLL.DTOs.Catalog;

public class SizeStockRequest(string sizeLabel, int stockQuantity)
{
    public string SizeLabel { get; init; } = sizeLabel;
    public int StockQuantity { get; init; } = stockQuantity;
}

public class SizeStockResponse
{
    public Guid Id { get; init; }
    public string SizeLabel { get; init; } = null!;
    public int StockQuantity { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}
