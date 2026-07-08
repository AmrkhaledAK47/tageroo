using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.CRM.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.CRM;

public class CustomerTagRelationConfiguration : IEntityTypeConfiguration<CustomerTagRelation>
{
    public void Configure(EntityTypeBuilder<CustomerTagRelation> builder)
    {
        builder.ToTable("customer_tag_relations");
        builder.HasKey(relation => new { relation.CustomerId, relation.TagId });
        builder.Property(relation => relation.CustomerId).HasColumnName("customer_id");
        builder.Property(relation => relation.TagId).HasColumnName("tag_id");
        builder.Property(relation => relation.TenantId).HasColumnName("tenant_id");
        builder.Property(relation => relation.Source).HasColumnName("source").HasMaxLength(50).HasDefaultValue(CustomerTagSources.Manual).IsRequired();
        builder.Property(relation => relation.AiConfidence).HasColumnName("ai_confidence").HasColumnType("numeric(4,3)");
        builder.Property(relation => relation.AppliedAt).HasColumnName("applied_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.HasIndex(relation => relation.TenantId).HasDatabaseName("IX_customer_tag_relations_tenant_id");
        builder.HasOne(relation => relation.Customer).WithMany(customer => customer.TagRelations).HasForeignKey(relation => relation.CustomerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(relation => relation.Tag).WithMany(tag => tag.CustomerRelations).HasForeignKey(relation => relation.TagId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(relation => relation.Tenant).WithMany().HasForeignKey(relation => relation.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", relation => relation.Customer.DeletedAt == null && relation.Tag.DeletedAt == null);
        builder.HasData(CustomerTagRelationSeed.Data);
    }
}
