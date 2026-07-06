using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("attachments");
        builder.HasKey(attachment => attachment.Id);
        builder.Property(attachment => attachment.Id).HasColumnName("id");
        builder.Property(attachment => attachment.TenantId).HasColumnName("tenant_id");
        builder.Property(attachment => attachment.MessageId).HasColumnName("message_id");
        builder.Property(attachment => attachment.Type).HasColumnName("type").HasMaxLength(50).IsRequired();
        builder.Property(attachment => attachment.Url).HasColumnName("url").HasColumnType("text").IsRequired();
        builder.Property(attachment => attachment.MimeType).HasColumnName("mime_type").HasMaxLength(100);
        builder.Property(attachment => attachment.FileSize).HasColumnName("file_size");
        builder.Property(attachment => attachment.Metadata).HasColumnName("metadata").HasColumnType("jsonb");
        builder.ConfigureTimestamps();
        builder.HasIndex(attachment => attachment.TenantId).HasDatabaseName("IX_attachments_tenant_id");
        builder.HasOne(attachment => attachment.Tenant).WithMany().HasForeignKey(attachment => attachment.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(attachment => attachment.Message).WithMany(message => message.Attachments).HasForeignKey(attachment => attachment.MessageId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", attachment => attachment.Message.Conversation.DeletedAt == null);
        builder.HasData(AttachmentSeed.Data);
    }
}
