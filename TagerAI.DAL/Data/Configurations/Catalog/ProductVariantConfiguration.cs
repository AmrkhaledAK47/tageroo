using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Catalog;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("product_variants");
        builder.HasKey(variant => variant.Id);
        builder.Property(variant => variant.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(variant => variant.TenantId).HasColumnName("tenant_id");
        builder.Property(variant => variant.ProductId).HasColumnName("product_id");
        builder.Property(variant => variant.Sku).HasColumnName("sku").HasMaxLength(100);
        builder.Property(variant => variant.Color).HasColumnName("color").HasMaxLength(100);
        builder.Property(variant => variant.Description).HasColumnName("description").HasColumnType("text");
        builder.Property(variant => variant.Price).HasColumnName("price").HasColumnType("numeric(10,2)");
        builder.Property(variant => variant.Status).HasColumnName("status").HasMaxLength(50).HasDefaultValue(ProductStatuses.Active).IsRequired();
        builder.Property(variant => variant.LowStockThreshold).HasColumnName("low_stock_threshold").HasDefaultValue(5);
        builder.Property(variant => variant.Images).HasColumnName("images").HasColumnType("jsonb").HasDefaultValueSql("'[]'::jsonb").IsRequired();
        builder.Property(variant => variant.DeletedAt).HasColumnName("deleted_at").HasColumnType("timestamp with time zone");
        builder.ConfigureAudit();
        builder.HasIndex(variant => variant.TenantId).HasDatabaseName("IX_product_variants_tenant_id");
        builder.HasIndex(variant => variant.ProductId).HasDatabaseName("IX_product_variants_product_id");
        builder.HasOne(variant => variant.Tenant).WithMany().HasForeignKey(variant => variant.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(variant => variant.Product).WithMany(product => product.Variants).HasForeignKey(variant => variant.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", variant => variant.DeletedAt == null);
        builder.HasData(ProductVariantSeed.Data);
    }
}
