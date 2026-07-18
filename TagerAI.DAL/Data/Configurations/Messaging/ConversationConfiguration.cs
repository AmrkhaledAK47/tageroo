using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");
        builder.HasKey(conversation => conversation.Id);
        builder.Property(conversation => conversation.Id).HasColumnName("id");
        builder.Property(conversation => conversation.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(conversation => conversation.CustomerId).HasColumnName("customer_id").IsRequired();
        builder.Property(conversation => conversation.ChannelId).HasColumnName("channel_id").IsRequired();
        builder.Property(conversation => conversation.ChannelType).HasColumnName("channel_type").HasMaxLength(50).IsRequired();
        builder.Property(conversation => conversation.InstagramThreadId).HasColumnName("instagram_thread_id").HasMaxLength(255);
        builder.Property(conversation => conversation.CustomerName).HasColumnName("customer_name").HasMaxLength(255);
        builder.Property(conversation => conversation.CustomerChannelHandle).HasColumnName("customer_channel_handle").HasMaxLength(255);
        builder.Property(conversation => conversation.UnreadCount).HasColumnName("unread_count").HasDefaultValue(0).IsRequired();
        builder.Property(conversation => conversation.LastMessagePreview).HasColumnName("last_message_preview").HasColumnType("text");
        builder.Property(conversation => conversation.LastMessageAt).HasColumnName("last_message_at").HasColumnType("timestamp with time zone");
        builder.Property(conversation => conversation.Status).HasColumnName("status").HasMaxLength(50).HasDefaultValue(ConversationStatuses.Open).IsRequired();
        builder.Property(conversation => conversation.AssignedTo).HasColumnName("assigned_to");
        builder.Property(conversation => conversation.DeletedAt).HasColumnName("deleted_at").HasColumnType("timestamp with time zone");
        builder.ConfigureTimestamps();
        builder.HasIndex(conversation => conversation.TenantId).HasDatabaseName("IX_conversations_tenant_id");
        builder.HasIndex(conversation => new { conversation.TenantId, conversation.Status, conversation.LastMessageAt }).IsDescending(false, false, true).HasDatabaseName("IX_conversations_tenant_status_last_message_at");
        builder.HasIndex(conversation => new { conversation.TenantId, conversation.LastMessageAt, conversation.Id }).IsDescending(false, true, true).HasDatabaseName("IX_conversations_tenant_last_message_at_id");
        builder.HasIndex(conversation => new { conversation.TenantId, conversation.ChannelId, conversation.LastMessageAt, conversation.Id })
            .IsDescending(false, false, true, true)
            .HasDatabaseName("IX_conversations_tenant_channel_last_message_at_id");
        builder.HasIndex(conversation => new { conversation.TenantId, conversation.ChannelId, conversation.InstagramThreadId })
            .IsUnique()
            .HasFilter("instagram_thread_id IS NOT NULL AND deleted_at IS NULL")
            .HasDatabaseName("UX_conversations_tenant_channel_instagram_thread_active");
        builder.HasIndex(conversation => new { conversation.TenantId, conversation.CustomerId }).HasDatabaseName("IX_conversations_tenant_customer");
        builder.HasIndex(conversation => new { conversation.TenantId, conversation.AssignedTo }).HasDatabaseName("IX_conversations_tenant_assigned_to");
        builder.HasOne(conversation => conversation.Tenant).WithMany(tenant => tenant.Conversations).HasForeignKey(conversation => conversation.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(conversation => conversation.Customer).WithMany(customer => customer.Conversations).HasForeignKey(conversation => conversation.CustomerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(conversation => conversation.Channel).WithMany(channel => channel.Conversations).HasForeignKey(conversation => conversation.ChannelId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(conversation => conversation.AssignedToUser).WithMany(user => user.AssignedConversations).HasForeignKey(conversation => conversation.AssignedTo).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter("SoftDelete", conversation => conversation.DeletedAt == null);
        builder.HasData(ConversationSeed.Data);
    }
}
