using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.CRM;

public class CustomerTagConfiguration : IEntityTypeConfiguration<CustomerTag>
{
    public void Configure(EntityTypeBuilder<CustomerTag> builder)
    {
        builder.ToTable("customer_tags");
        builder.HasKey(tag => tag.Id);
        builder.Property(tag => tag.Id).HasColumnName("id");
        builder.Property(tag => tag.TenantId).HasColumnName("tenant_id");
        builder.Property(tag => tag.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(tag => tag.Color).HasColumnName("color").HasMaxLength(7).IsRequired();
        builder.Property(tag => tag.DeletedAt).HasColumnName("deleted_at").HasColumnType("timestamp with time zone");
        builder.ConfigureAudit();
        builder.HasIndex(tag => tag.TenantId).HasDatabaseName("IX_customer_tags_tenant_id");
        builder.HasIndex(tag => new { tag.TenantId, tag.Name }).IsUnique().HasDatabaseName("IX_customer_tags_tenant_name");
        builder.HasOne(tag => tag.Tenant).WithMany().HasForeignKey(tag => tag.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", tag => tag.DeletedAt == null);
        builder.HasData(CustomerTagSeed.Data);
    }
}
