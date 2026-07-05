using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Orders;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(item => item.TenantId).HasColumnName("tenant_id");
        builder.Property(item => item.OrderId).HasColumnName("order_id");
        builder.Property(item => item.ProductVariantSizeStockId).HasColumnName("product_variant_size_stock_id");
        builder.Property(item => item.ProductName).HasColumnName("product_name").HasMaxLength(255).IsRequired();
        builder.Property(item => item.VariantLabel).HasColumnName("variant_label").HasMaxLength(255);
        builder.Property(item => item.SizeLabel).HasColumnName("size_label").HasMaxLength(50);
        builder.Property(item => item.UnitPrice).HasColumnName("unit_price").HasColumnType("numeric(10,2)");
        builder.Property(item => item.Quantity).HasColumnName("quantity");
        builder.Property(item => item.Subtotal).HasColumnName("subtotal").HasColumnType("numeric(10,2)");
        builder.ConfigureTimestamps();
        builder.HasIndex(item => item.TenantId).HasDatabaseName("IX_order_items_tenant_id");
        builder.HasIndex(item => item.OrderId).HasDatabaseName("IX_order_items_order_id");
        builder.HasOne(item => item.Tenant).WithMany().HasForeignKey(item => item.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.Order).WithMany(order => order.OrderItems).HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.ProductVariantSizeStock).WithMany(stock => stock.OrderItems).HasForeignKey(item => item.ProductVariantSizeStockId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter("SoftDelete", item => item.Order.Customer.DeletedAt == null);
        builder.HasData(OrderSeed.OrderItemsData);
    }
}
