using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.TenantId)
            .HasColumnName("tenant_id");

        builder.Property(p => p.Name)
            .HasColumnName("name")
            .HasMaxLength(255);

        builder.Property(p => p.Sku)
            .HasColumnName("sku")
            .HasMaxLength(100);

        builder.HasIndex(p => p.TenantId)
            .HasDatabaseName("IX_products_tenant_id");

        builder.HasOne(p => p.Tenant)
            .WithMany(t => t.Products)
            .HasForeignKey(p => p.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Orders)
            .WithMany(o => o.Products)
            .UsingEntity(j => j.ToTable("order_products"));
    }
}
