namespace TagerAI.DAL.Data.Models;

public sealed class MessageProductAttachment : ITenantScoped, IHasTimestamps
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid MessageId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal Price { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public string ProductUrl { get; set; } = null!;
    public int SortOrder { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Message Message { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
