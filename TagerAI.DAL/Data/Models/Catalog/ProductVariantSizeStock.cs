namespace TagerAI.DAL.Data.Models;

public class ProductVariantSizeStock : ITenantScoped, IHasTimestamps
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid ProductVariantId { get; set; }

    public string SizeLabel { get; set; } = null!;

    public int StockQuantity { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public ProductVariant ProductVariant { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
}
