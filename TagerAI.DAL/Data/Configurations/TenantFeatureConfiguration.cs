using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations;

public class TenantFeatureConfiguration : IEntityTypeConfiguration<TenantFeature>
{
    public void Configure(EntityTypeBuilder<TenantFeature> builder)
    {
        builder.ToTable("tenant_features");
        
        builder.HasKey(tf => tf.Id);
        builder.Property(tf => tf.Id).HasColumnName("id");
        
        builder.Property(tf => tf.TenantId).HasColumnName("tenant_id").IsRequired();
        
        builder.Property(tf => tf.FeatureKey).HasColumnName("feature_key").HasMaxLength(100).IsRequired();
        
        builder.Property(tf => tf.IsEnabled).HasColumnName("is_enabled").IsRequired();
        
        builder.Property(tf => tf.Metadata).HasColumnName("metadata").HasColumnType("jsonb");
        
        builder.Property(tf => tf.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();

        builder.HasIndex(tf => new { tf.TenantId, tf.FeatureKey })
            .IsUnique()
            .HasDatabaseName("UX_tenant_features_tenant_feature_key");

        builder.HasOne(tf => tf.Tenant)
            .WithMany()
            .HasForeignKey(tf => tf.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
