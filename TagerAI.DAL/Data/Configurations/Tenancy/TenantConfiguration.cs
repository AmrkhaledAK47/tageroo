using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Tenancy;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants");
        builder.HasKey(tenant => tenant.Id);
        builder.Property(tenant => tenant.Id).HasColumnName("id");
        builder.Property(tenant => tenant.StoreName).HasColumnName("store_name").HasMaxLength(255).IsRequired();
        builder.Property(tenant => tenant.Slug).HasColumnName("slug").HasMaxLength(100).IsRequired();
        builder.Property(tenant => tenant.Status).HasColumnName("status").HasMaxLength(50).HasDefaultValue(TenantStatuses.Active).IsRequired();
        builder.Property(tenant => tenant.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.Property(tenant => tenant.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.Property(tenant => tenant.CreatedBy).HasColumnName("created_by");
        builder.Property(tenant => tenant.UpdatedBy).HasColumnName("updated_by");
        builder.HasIndex(tenant => tenant.Slug).IsUnique().HasDatabaseName("IX_tenants_slug");
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(tenant => tenant.CreatedBy).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(tenant => tenant.UpdatedBy).OnDelete(DeleteBehavior.SetNull);
        builder.HasData(TenantSeed.Data);
    }
}
