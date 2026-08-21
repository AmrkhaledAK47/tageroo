using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models.CRM;

namespace TagerAI.DAL.Data.Configurations.CRM
{
    public class CustomerInsightConfiguration : IEntityTypeConfiguration<CustomerInsight>
    {
        public void Configure(EntityTypeBuilder<CustomerInsight> builder)
        {
            builder.ToTable("customer_insights");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id");
            builder.Property(x => x.TenantId).HasColumnName("tenant_id");
            builder.Property(x => x.CustomerId).HasColumnName("customer_id");
            builder.Property(x => x.InsightKey).HasColumnName("insight_key").HasMaxLength(100).IsRequired();
            builder.Property(x => x.InsightValue).HasColumnName("insight_value").HasColumnType("text").IsRequired();
            builder.Property(x => x.Confidence).HasColumnName("confidence").HasColumnType("decimal(4,3)");

            builder.ConfigureTimestamps();

            builder.HasIndex(x => new { x.TenantId, x.CustomerId, x.InsightKey })
                .IsUnique()
                .HasDatabaseName("UX_customer_insights_tenant_customer_key");

            builder.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}