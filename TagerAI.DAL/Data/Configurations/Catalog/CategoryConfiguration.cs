using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Catalog;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");
        builder.HasKey(category => category.Id);
        builder.Property(category => category.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(category => category.TenantId).HasColumnName("tenant_id");
        builder.Property(category => category.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.ConfigureTimestamps();
        builder.HasIndex(category => category.TenantId).HasDatabaseName("IX_categories_tenant_id");
        builder.HasIndex(category => new { category.TenantId, category.Name }).IsUnique().HasDatabaseName("IX_categories_tenant_name");
        builder.HasOne(category => category.Tenant).WithMany(tenant => tenant.Categories).HasForeignKey(category => category.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasData(CategorySeed.Data);
    }
}
