using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Id).HasColumnName("id");
        builder.Property(message => message.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(message => message.ConversationId).HasColumnName("conversation_id").IsRequired();
        builder.Property(message => message.SenderType).HasColumnName("sender_type").HasMaxLength(50).IsRequired();
        builder.Property(message => message.SenderId).HasColumnName("sender_id");
        builder.Property(message => message.ChannelMessageId).HasColumnName("channel_message_id").HasMaxLength(255);
        builder.Property(message => message.Content).HasColumnName("content").HasColumnType("text").IsRequired();
        builder.Property(message => message.ContentType).HasColumnName("content_type").HasMaxLength(50).HasDefaultValue(MessageContentTypes.Text).IsRequired();
        builder.Property(message => message.AiGenerated).HasColumnName("ai_generated").HasDefaultValue(false).IsRequired();
        builder.Property(message => message.DeliveryStatus).HasColumnName("delivery_status").HasMaxLength(50).HasDefaultValue(MessageDeliveryStatuses.Pending).IsRequired();
        builder.Property(message => message.Metadata).HasColumnName("metadata").HasColumnType("jsonb");
        builder.Property(message => message.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.HasIndex(message => message.TenantId).HasDatabaseName("IX_messages_tenant_id");
        builder.HasIndex(message => new { message.ConversationId, message.CreatedAt }).IsDescending(false, true).HasDatabaseName("IX_messages_conversation_created_at");
        builder.HasIndex(message => message.ChannelMessageId).HasDatabaseName("IX_messages_channel_message_id");
        builder.HasOne(message => message.Tenant).WithMany().HasForeignKey(message => message.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(message => message.Conversation).WithMany(conversation => conversation.Messages).HasForeignKey(message => message.ConversationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(message => message.Sender).WithMany().HasForeignKey(message => message.SenderId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter("SoftDelete", message => message.Conversation.DeletedAt == null);
        builder.HasData(MessageSeed.Data);
    }
}
