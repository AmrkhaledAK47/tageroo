using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations
{
    public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(e => e.TenantId)
                .IsRequired();

            builder.Property(e => e.ProductId)
                .IsRequired();

            builder.Property(e => e.Sku)
                .HasMaxLength(100);

            builder.Property(e => e.Color)
                .HasMaxLength(100);

            builder.Property(e => e.Description)
                .HasColumnType("text");

            builder.Property(e => e.Price)
                .IsRequired()
                .HasColumnType("numeric(10,2)");

            builder.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("active");

            builder.Property(e => e.LowStockThreshold)
                .IsRequired()
                .HasDefaultValue(5);

            builder.Property(e => e.Images)
                .IsRequired()
                .HasColumnType("jsonb")
                .HasDefaultValueSql("'[]'::jsonb");

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            builder.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()");

            // Soft delete global filter
            builder.HasQueryFilter(e => e.DeletedAt == null);

            // Indexes
            builder.HasIndex(e => e.TenantId);
            builder.HasIndex(e => e.ProductId);

            // Relationships
            builder.HasOne(e => e.Tenant)
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Product)
                .WithMany(p => p.Variants)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.UpdatedByUser)
                .WithMany()
                .HasForeignKey(e => e.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
