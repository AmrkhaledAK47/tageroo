using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Orders;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("order_status_history");
        builder.HasKey(history => history.Id);
        builder.Property(history => history.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(history => history.TenantId).HasColumnName("tenant_id");
        builder.Property(history => history.OrderId).HasColumnName("order_id");
        builder.Property(history => history.FromStatus).HasColumnName("from_status").HasMaxLength(50);
        builder.Property(history => history.ToStatus).HasColumnName("to_status").HasMaxLength(50).IsRequired();
        builder.Property(history => history.ChangedBy).HasColumnName("changed_by");
        builder.Property(history => history.ChangedByAi).HasColumnName("changed_by_ai").HasDefaultValue(false);
        builder.Property(history => history.Note).HasColumnName("note").HasColumnType("text");
        builder.Property(history => history.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.HasIndex(history => history.TenantId).HasDatabaseName("IX_order_status_history_tenant_id");
        builder.HasIndex(history => new { history.OrderId, history.CreatedAt }).HasDatabaseName("IX_order_status_history_order_created_at");
        builder.HasOne(history => history.Tenant).WithMany().HasForeignKey(history => history.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(history => history.Order).WithMany(order => order.StatusHistory).HasForeignKey(history => history.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(history => history.ChangedByUser).WithMany().HasForeignKey(history => history.ChangedBy).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter("SoftDelete", history => history.Order.Customer.DeletedAt == null);
        builder.HasData(OrderSeed.StatusHistoryData);
    }
}
