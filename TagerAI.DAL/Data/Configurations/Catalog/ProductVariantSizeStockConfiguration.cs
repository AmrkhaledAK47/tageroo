using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Catalog;

public class ProductVariantSizeStockConfiguration : IEntityTypeConfiguration<ProductVariantSizeStock>
{
    public void Configure(EntityTypeBuilder<ProductVariantSizeStock> builder)
    {
        builder.ToTable("product_variant_size_stocks");
        builder.HasKey(stock => stock.Id);
        builder.Property(stock => stock.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(stock => stock.TenantId).HasColumnName("tenant_id");
        builder.Property(stock => stock.ProductVariantId).HasColumnName("product_variant_id");
        builder.Property(stock => stock.SizeLabel).HasColumnName("size_label").HasMaxLength(50).IsRequired();
        builder.Property(stock => stock.StockQuantity).HasColumnName("stock_quantity").HasDefaultValue(0);
        builder.ConfigureTimestamps();
        builder.HasIndex(stock => stock.TenantId).HasDatabaseName("IX_product_variant_size_stocks_tenant_id");
        builder.HasIndex(stock => stock.ProductVariantId).HasDatabaseName("IX_product_variant_size_stocks_product_variant_id");
        builder.HasIndex(stock => new { stock.ProductVariantId, stock.SizeLabel }).IsUnique().HasDatabaseName("IX_product_variant_size_stocks_variant_size");
        builder.HasOne(stock => stock.Tenant).WithMany().HasForeignKey(stock => stock.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(stock => stock.ProductVariant).WithMany(variant => variant.SizeStocks).HasForeignKey(stock => stock.ProductVariantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", stock => stock.ProductVariant.DeletedAt == null);
        builder.HasData(ProductVariantStockSeed.Data);
    }
}
