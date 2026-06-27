using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .HasColumnName("id");

        builder.Property(o => o.TenantId)
            .HasColumnName("tenant_id");

        builder.Property(o => o.CustomerId)
            .HasColumnName("customer_id");

        builder.Property(o => o.ConversationId)
            .HasColumnName("conversation_id");

        builder.Property(o => o.Status)
            .HasColumnName("status")
            .HasMaxLength(50);

        builder.Property(o => o.TotalAmount)
            .HasColumnName("total_amount");

        builder.Property(o => o.ConfirmedAt)
            .HasColumnName("confirmed_at")
            .HasColumnType("timestamp with time zone");

        builder.Property(o => o.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(o => o.TenantId)
            .HasDatabaseName("IX_orders_tenant_id");

        builder.HasIndex(o => o.CustomerId)
            .HasDatabaseName("IX_orders_customer_id");

        builder.HasIndex(o => o.ConversationId)
            .HasDatabaseName("IX_orders_conversation_id");

        builder.HasOne(o => o.Tenant)
            .WithMany(t => t.Orders)
            .HasForeignKey(o => o.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.Conversation)
            .WithMany(cv => cv.Orders)
            .HasForeignKey(o => o.ConversationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
