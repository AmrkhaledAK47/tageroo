using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items");

        builder.HasKey(oi => oi.Id);

        builder.Property(oi => oi.Id)
            .HasColumnName("id");

        builder.Property(oi => oi.OrderId)
            .HasColumnName("order_id");

        builder.Property(oi => oi.ProductId)
            .HasColumnName("product_id");

        builder.Property(oi => oi.VariantLabel)
            .HasColumnName("variant_label")
            .HasMaxLength(255);

        builder.Property(oi => oi.UnitPrice)
            .HasColumnName("unit_price");

        builder.Property(oi => oi.Quantity)
            .HasColumnName("quantity");

        builder.HasIndex(oi => oi.OrderId)
            .HasDatabaseName("IX_order_items_order_id");

        builder.HasIndex(oi => oi.ProductId)
            .HasDatabaseName("IX_order_items_product_id");

        builder.HasOne(oi => oi.Order)
            .WithMany()
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
