using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations.Catalog;

public class ProductEmbeddingConfiguration : IEntityTypeConfiguration<ProductEmbedding>
{
    public void Configure(EntityTypeBuilder<ProductEmbedding> builder)
    {
        builder.ToTable("product_embeddings");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        builder.Property(e => e.ProductVariantId).HasColumnName("product_variant_id");
        builder.Property(e => e.Embedding).HasColumnName("embedding").HasColumnType("vector(1536)").IsRequired();
        builder.Property(e => e.IsActive).HasColumnName("is_active").IsRequired();

        // Uses ConfigureTimestamps (not ConfigureAudit) — this is derived data with no
        // created_by / updated_by audit trail, matching the pattern of ProductVariantSizeStock.
        builder.ConfigureTimestamps();

        // UNIQUE(product_variant_id) — one embedding per variant.
        // The US-2 embedding pipeline will upsert on conflict against this constraint.
        builder.HasIndex(e => e.ProductVariantId)
               .IsUnique()
               .HasDatabaseName("IX_product_embeddings_product_variant_id");

        builder.HasIndex(e => e.TenantId)
               .HasDatabaseName("IX_product_embeddings_tenant_id");

        builder.HasOne(e => e.Tenant)
               .WithMany()
               .HasForeignKey(e => e.TenantId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.ProductVariant)
               .WithMany()
               .HasForeignKey(e => e.ProductVariantId)
               .OnDelete(DeleteBehavior.Cascade);

        // Note: no soft-delete query filter here — this is derived data with no deleted_at column.
        // The tenant-scope query filter is applied automatically to all ITenantScoped entities
        // by AppDbContext.ApplyTenantQueryFilters().
    }
}
