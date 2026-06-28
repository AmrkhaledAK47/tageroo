namespace TagerAI.DAL.Data.Models;

public class OrderItem : ITenantScoped, IHasTimestamps
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid OrderId { get; set; }

    public Guid? ProductVariantSizeStockId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? VariantLabel { get; set; }

    public string? SizeLabel { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal Subtotal { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Order Order { get; set; } = null!;

    public ProductVariantSizeStock? ProductVariantSizeStock { get; set; }
}
