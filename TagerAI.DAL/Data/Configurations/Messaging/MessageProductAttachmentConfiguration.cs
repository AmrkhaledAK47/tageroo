using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public sealed class MessageProductAttachmentConfiguration : IEntityTypeConfiguration<MessageProductAttachment>
{
    public void Configure(EntityTypeBuilder<MessageProductAttachment> builder)
    {
        builder.ToTable("message_product_attachments");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.ProductName).HasMaxLength(255).IsRequired();
        builder.Property(item => item.Price).HasColumnType("numeric(10,2)").IsRequired();
        builder.Property(item => item.CurrencyCode).HasMaxLength(3).IsFixedLength().IsRequired();
        builder.Property(item => item.ImageUrl).HasColumnType("text").IsRequired();
        builder.Property(item => item.ProductUrl).HasColumnType("text").IsRequired();
        builder.ConfigureTimestamps();
        builder.HasIndex(item => new { item.TenantId, item.MessageId, item.SortOrder })
            .IsUnique()
            .HasDatabaseName("UX_message_product_attachments_message_order");
        builder.HasIndex(item => new { item.TenantId, item.ProductId })
            .HasDatabaseName("IX_message_product_attachments_product");
        builder.HasOne(item => item.Message)
            .WithMany(message => message.ProductAttachments)
            .HasForeignKey(item => item.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
