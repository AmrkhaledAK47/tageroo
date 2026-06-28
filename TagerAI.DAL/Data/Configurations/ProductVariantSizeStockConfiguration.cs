using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations
{
    public class ProductVariantSizeStockConfiguration: IEntityTypeConfiguration<ProductVariantSizeStock>
    {
        public void Configure(EntityTypeBuilder<ProductVariantSizeStock> builder)
        {

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(e => e.TenantId)
                .IsRequired();

            builder.Property(e => e.ProductVariantId)
                .IsRequired();

            builder.Property(e => e.SizeLabel)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.StockQuantity)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            builder.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()");

            // Indexes
            builder.HasIndex(e => e.TenantId);

            builder.HasIndex(e => e.ProductVariantId);

            builder.HasIndex(e => new { e.ProductVariantId, e.SizeLabel })
                .IsUnique();

            // Relationships
            builder.HasOne(e => e.Tenant)
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ProductVariant)
                .WithMany(v => v.SizeStocks)
                .HasForeignKey(e => e.ProductVariantId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);
        }
    }
}
