using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(e => e.TenantId)
                .IsRequired();

            builder.Property(e => e.OrderId)
                .IsRequired();

            builder.Property(e => e.ProductName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(e => e.VariantLabel)
                .HasMaxLength(255);

            builder.Property(e => e.SizeLabel)
                .HasMaxLength(50);

            builder.Property(e => e.UnitPrice)
                .IsRequired()
                .HasColumnType("numeric(10,2)");

            builder.Property(e => e.Quantity)
                .IsRequired();

            builder.Property(e => e.Subtotal)
                .IsRequired()
                .HasColumnType("numeric(10,2)");

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            builder.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()");

            // Indexes
            builder.HasIndex(e => e.TenantId);
            builder.HasIndex(e => e.OrderId);

            // Relationships
            builder.HasOne(e => e.Tenant)
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.ProductVariantSizeStock)
                .WithMany(s => s.OrderItems)
                .HasForeignKey(e => e.ProductVariantSizeStockId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
