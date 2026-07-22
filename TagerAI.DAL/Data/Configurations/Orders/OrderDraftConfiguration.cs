using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations.Orders;

public class OrderDraftConfiguration : IEntityTypeConfiguration<OrderDraft>
{
    public void Configure(EntityTypeBuilder<OrderDraft> builder)
    {
        builder.ToTable("order_drafts");
        builder.HasKey(draft => draft.Id);
        builder.Property(draft => draft.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(draft => draft.TenantId).HasColumnName("tenant_id");
        builder.Property(draft => draft.ConversationId).HasColumnName("conversation_id");
        builder.Property(draft => draft.CustomerId).HasColumnName("customer_id");
        builder.Property(draft => draft.Items).HasColumnName("items").HasColumnType("jsonb").IsRequired();
        builder.Property(draft => draft.Source).HasColumnName("source").HasMaxLength(20).HasDefaultValue("manual").IsRequired();
        builder.Property(draft => draft.AiMeta).HasColumnName("ai_meta").HasColumnType("jsonb");
        
        builder.ConfigureAudit();
        
        builder.HasIndex(draft => draft.TenantId).HasDatabaseName("IX_order_drafts_tenant_id");
        // Business rule: Exactly one draft per conversation.
        builder.HasIndex(draft => draft.ConversationId).IsUnique().HasDatabaseName("IX_order_drafts_conversation_id");
        
        builder.HasOne(draft => draft.Tenant).WithMany().HasForeignKey(draft => draft.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(draft => draft.Conversation).WithMany().HasForeignKey(draft => draft.ConversationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(draft => draft.Customer).WithMany().HasForeignKey(draft => draft.CustomerId).OnDelete(DeleteBehavior.Cascade);
    }
}
