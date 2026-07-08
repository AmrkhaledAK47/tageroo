using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Catalog;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(product => product.TenantId).HasColumnName("tenant_id");
        builder.Property(product => product.CategoryId).HasColumnName("category_id");
        builder.Property(product => product.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(product => product.Description).HasColumnName("description").HasColumnType("text");
        builder.Property(product => product.BasePrice).HasColumnName("base_price").HasColumnType("numeric(10,2)");
        builder.Property(product => product.Status).HasColumnName("status").HasMaxLength(50).HasDefaultValue(ProductStatuses.Active).IsRequired();
        builder.Property(product => product.DeletedAt).HasColumnName("deleted_at").HasColumnType("timestamp with time zone");
        builder.ConfigureAudit();
        builder.HasIndex(product => product.TenantId).HasDatabaseName("IX_products_tenant_id");
        builder.HasIndex(product => new { product.TenantId, product.Status }).HasDatabaseName("IX_products_tenant_status");
        builder.HasOne(product => product.Tenant).WithMany(tenant => tenant.Products).HasForeignKey(product => product.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(product => product.Category).WithMany(category => category.Products).HasForeignKey(product => product.CategoryId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter("SoftDelete", product => product.DeletedAt == null);
        builder.HasData(ProductSeed.Data);
    }
}
