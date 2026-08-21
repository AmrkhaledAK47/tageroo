namespace TagerAI.BLL.DTOs.Channels;

public sealed class MessageProductAttachmentDto
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = null!;
    public decimal Price { get; init; }
    public string CurrencyCode { get; init; } = null!;
    public string ImageUrl { get; init; } = null!;
    public string ProductUrl { get; init; } = null!;
    public int SortOrder { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
