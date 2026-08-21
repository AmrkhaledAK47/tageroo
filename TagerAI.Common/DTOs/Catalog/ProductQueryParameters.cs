namespace TagerAI.Common.DTOs.Catalog;

public class ProductQueryParameters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string? Status { get; set; }
    public Guid? CategoryId { get; set; }
    public string? Search { get; set; }
}
