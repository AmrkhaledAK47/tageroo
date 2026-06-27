using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");

        builder.HasKey(cv => cv.Id);

        builder.Property(cv => cv.Id)
            .HasColumnName("id");

        builder.Property(cv => cv.TenantId)
            .HasColumnName("tenant_id");

        builder.Property(cv => cv.CustomerId)
            .HasColumnName("customer_id");

        builder.Property(cv => cv.Sentiment)
            .HasColumnName("sentiment")
            .HasMaxLength(50);

        builder.Property(cv => cv.SentimentScore)
            .HasColumnName("sentiment_score");

        builder.Property(cv => cv.LastMessageAt)
            .HasColumnName("last_message_at")
            .HasColumnType("timestamp with time zone");

        builder.Property(cv => cv.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(cv => cv.TenantId)
            .HasDatabaseName("IX_conversations_tenant_id");

        builder.HasIndex(cv => cv.CustomerId)
            .HasDatabaseName("IX_conversations_customer_id");

        builder.HasOne(cv => cv.Tenant)
            .WithMany(t => t.Conversations)
            .HasForeignKey(cv => cv.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cv => cv.Customer)
            .WithMany(c => c.Conversations)
            .HasForeignKey(cv => cv.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(cv => cv.Orders)
            .WithOne(o => o.Conversation)
            .HasForeignKey(o => o.ConversationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
