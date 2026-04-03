using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        builder.Property(tenant => tenant.Name)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(tenant => tenant.Plan)
            .HasMaxLength(50)
            .HasDefaultValue("starter")
            .IsRequired();

        builder.Property(tenant => tenant.BusinessType)
            .HasMaxLength(100);

        builder.Property(tenant => tenant.Settings)
            .HasColumnType("nvarchar(max)");

        builder.Property(tenant => tenant.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");
    }
}
