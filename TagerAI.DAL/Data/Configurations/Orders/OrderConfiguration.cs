using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Orders;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(order => order.TenantId).HasColumnName("tenant_id");
        builder.Property(order => order.CustomerId).HasColumnName("customer_id");
        builder.Property(order => order.ConversationId).HasColumnName("conversation_id");
        builder.Property(order => order.OrderNumber).HasColumnName("order_number").HasMaxLength(50).IsRequired();
        builder.Property(order => order.CurrentState).HasColumnName("current_state").HasMaxLength(50).HasDefaultValue(OrderStates.Received).IsRequired();
        builder.Property(order => order.TotalAmount).HasColumnName("total_amount").HasColumnType("numeric(10,2)");
        builder.Property(order => order.Phone).HasColumnName("phone").HasMaxLength(50);
        builder.Property(order => order.ShippingAddress).HasColumnName("shipping_address").HasColumnType("text");
        builder.Property(order => order.City).HasColumnName("city").HasMaxLength(100);
        builder.Property(order => order.SpecialInstructions).HasColumnName("special_instructions").HasColumnType("text");
        builder.Property(order => order.SourceType).HasColumnName("source_type").HasMaxLength(50).HasDefaultValue(OrderSourceTypes.Manual).IsRequired();
        builder.Property(order => order.ConfirmedByAi).HasColumnName("confirmed_by_ai").HasDefaultValue(false);
        builder.Property(order => order.AssignedTo).HasColumnName("assigned_to");
        builder.Property(order => order.ConfirmationSent).HasColumnName("confirmation_sent").HasDefaultValue(false);
        builder.Property(order => order.ConfirmationSentAt).HasColumnName("confirmation_sent_at").HasColumnType("timestamp with time zone");
        builder.Property(order => order.ExportedAt).HasColumnName("exported_at").HasColumnType("timestamp with time zone");
        builder.Property(order => order.UndoDeadline).HasColumnName("undo_deadline").HasColumnType("timestamp with time zone");
        builder.Property(order => order.AutoSendStatus).HasColumnName("auto_send_status").HasMaxLength(50);
        builder.ConfigureAudit();
        builder.HasIndex(order => order.TenantId).HasDatabaseName("IX_orders_tenant_id");
        builder.HasIndex(order => new { order.TenantId, order.CurrentState }).HasDatabaseName("IX_orders_tenant_current_state");
        builder.HasIndex(order => new { order.TenantId, order.CustomerId }).HasDatabaseName("IX_orders_tenant_customer");
        builder.HasIndex(order => new { order.TenantId, order.OrderNumber }).IsUnique().HasDatabaseName("IX_orders_tenant_order_number");
        builder.HasOne(order => order.Tenant).WithMany(tenant => tenant.Orders).HasForeignKey(order => order.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(order => order.Customer).WithMany(customer => customer.Orders).HasForeignKey(order => order.CustomerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(order => order.Conversation).WithMany(conversation => conversation.Orders).HasForeignKey(order => order.ConversationId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(order => order.AssignedToUser).WithMany(user => user.AssignedOrders).HasForeignKey(order => order.AssignedTo).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter("SoftDelete", order => order.Customer.DeletedAt == null);
        builder.HasData(OrderSeed.Data);
    }
}
