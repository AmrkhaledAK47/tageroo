using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public sealed class ChannelActionDeliveryConfiguration : IEntityTypeConfiguration<ChannelActionDelivery>
{
    public void Configure(EntityTypeBuilder<ChannelActionDelivery> builder)
    {
        builder.ToTable("channel_action_deliveries");
        builder.HasKey(delivery => delivery.Id);
        builder.Property(delivery => delivery.TenantId).IsRequired();
        builder.Property(delivery => delivery.ChannelId).IsRequired();
        builder.Property(delivery => delivery.ConversationId).IsRequired();
        builder.Property(delivery => delivery.Provider).HasMaxLength(50).IsRequired();
        builder.Property(delivery => delivery.ActionType).HasMaxLength(50).IsRequired();
        builder.Property(delivery => delivery.RecipientExternalId).HasMaxLength(255);
        builder.Property(delivery => delivery.Status)
            .HasMaxLength(50)
            .HasDefaultValue(ChannelActionDeliveryStatuses.Pending)
            .IsRequired();
        builder.Property(delivery => delivery.LastError).HasColumnType("text");
        builder.Property(delivery => delivery.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .IsRequired();
        builder.Property(delivery => delivery.NextAttemptAt).HasColumnType("timestamp with time zone");
        builder.Property(delivery => delivery.LeaseExpiresAt).HasColumnType("timestamp with time zone");
        builder.Property(delivery => delivery.ProcessedAt).HasColumnType("timestamp with time zone");

        builder.HasIndex(delivery => new { delivery.Status, delivery.NextAttemptAt, delivery.CreatedAt })
            .HasDatabaseName("IX_channel_action_deliveries_processing");
        builder.HasIndex(delivery => new { delivery.TenantId, delivery.ConversationId, delivery.ActionType })
            .IsUnique()
            .HasFilter("status IN ('pending', 'processing')")
            .HasDatabaseName("UX_channel_action_deliveries_active_action");

        builder.HasOne(delivery => delivery.Tenant)
            .WithMany()
            .HasForeignKey(delivery => delivery.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(delivery => delivery.Channel)
            .WithMany()
            .HasForeignKey(delivery => delivery.ChannelId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(delivery => delivery.Conversation)
            .WithMany()
            .HasForeignKey(delivery => delivery.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
