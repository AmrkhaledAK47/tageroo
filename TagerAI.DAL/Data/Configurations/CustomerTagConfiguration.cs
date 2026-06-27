using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations;

public class CustomerTagConfiguration : IEntityTypeConfiguration<CustomerTag>
{
    public void Configure(EntityTypeBuilder<CustomerTag> builder)
    {
        builder.ToTable("customer_tags");

        builder.HasKey(ct => ct.Id);

        builder.Property(ct => ct.Id)
            .HasColumnName("id");

        builder.Property(ct => ct.CustomerId)
            .HasColumnName("customer_id");

        builder.Property(ct => ct.Tag)
            .HasColumnName("tag")
            .HasMaxLength(100);

        builder.Property(ct => ct.Source)
            .HasColumnName("source")
            .HasMaxLength(100);

        builder.Property(ct => ct.AppliedAt)
            .HasColumnName("applied_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(ct => ct.CustomerId)
            .HasDatabaseName("IX_customer_tags_customer_id");

        builder.HasOne(ct => ct.Customer)
            .WithMany(c => c.Customers)
            .HasForeignKey(ct => ct.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
