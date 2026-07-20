namespace TagerAI.BLL.DTOs.Catalog;

public sealed class PublicProductDto
{
    public Guid Id { get; init; }
    public string StoreSlug { get; init; } = null!;
    public string StoreName { get; init; } = null!;
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public string CurrencyCode { get; init; } = null!;
    public string ImageUrl { get; init; } = null!;
}
