using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Tenancy;

public class TenantFeatureConfiguration : IEntityTypeConfiguration<TenantFeature>
{
    public void Configure(EntityTypeBuilder<TenantFeature> builder)
    {
        builder.ToTable("tenant_features");
        builder.HasKey(feature => feature.Id);
        builder.Property(feature => feature.Id).HasColumnName("id");
        builder.Property(feature => feature.TenantId).HasColumnName("tenant_id");
        builder.Property(feature => feature.FeatureKey).HasColumnName("feature_key").HasMaxLength(100).IsRequired();
        builder.Property(feature => feature.IsEnabled).HasColumnName("is_enabled").HasDefaultValue(false);
        builder.Property(feature => feature.Metadata).HasColumnName("metadata").HasColumnType("jsonb");
        builder.Property(feature => feature.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.HasIndex(feature => feature.TenantId).HasDatabaseName("IX_tenant_features_tenant_id");
        builder.HasIndex(feature => new { feature.TenantId, feature.FeatureKey }).IsUnique().HasDatabaseName("IX_tenant_features_tenant_feature_key");
        builder.HasOne(feature => feature.Tenant).WithMany(tenant => tenant.Features).HasForeignKey(feature => feature.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasData(TenantFeatureSeed.Data);
    }
}
