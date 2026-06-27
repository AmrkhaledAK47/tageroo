using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants");

        builder.HasKey(t => t.Id);

        builder.Property(tenant => tenant.Id)
            .HasColumnName("id");

        builder.Property(tenant => tenant.Name)
            .HasColumnName("name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(tenant => tenant.Plan)
            .HasColumnName("plan")
            .HasMaxLength(50)
            .HasDefaultValue("starter")
            .IsRequired();

        builder.Property(tenant => tenant.BusinessType)
            .HasColumnName("business_type")
            .HasMaxLength(100);

        builder.Property(tenant => tenant.Settings)
            .HasColumnName("settings")
            .HasColumnType("varchar(600)");

        builder.Property(tenant => tenant.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(tenant => tenant.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone");

        builder.Property(tenant => tenant.CreatedBy)
            .HasColumnName("created_by");

        builder.Property(tenant => tenant.UpdatedBy)
            .HasColumnName("updated_by");
    }
}
