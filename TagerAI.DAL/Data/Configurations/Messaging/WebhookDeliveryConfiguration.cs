using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public class WebhookDeliveryConfiguration : IEntityTypeConfiguration<WebhookDelivery>
{
    public void Configure(EntityTypeBuilder<WebhookDelivery> builder)
    {
        builder.ToTable("webhook_deliveries");
        builder.HasKey(delivery => delivery.Id);
        builder.Property(delivery => delivery.Provider).HasMaxLength(50).IsRequired();
        builder.Property(delivery => delivery.BodyHash).HasMaxLength(64).IsRequired();
        builder.Property(delivery => delivery.Payload).HasColumnType("jsonb").IsRequired();
        builder.Property(delivery => delivery.Status).HasMaxLength(50).HasDefaultValue(WebhookDeliveryStatuses.Pending).IsRequired();
        builder.Property(delivery => delivery.LastError).HasColumnType("text");
        builder.Property(delivery => delivery.ReceivedAt).HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(delivery => delivery.NextAttemptAt).HasColumnType("timestamp with time zone");
        builder.Property(delivery => delivery.LeaseExpiresAt).HasColumnType("timestamp with time zone");
        builder.Property(delivery => delivery.ProcessedAt).HasColumnType("timestamp with time zone");
        builder.HasIndex(delivery => new { delivery.Provider, delivery.BodyHash }).IsUnique().HasDatabaseName("UX_webhook_deliveries_provider_body_hash");
        builder.HasIndex(delivery => new { delivery.Status, delivery.NextAttemptAt, delivery.ReceivedAt }).HasDatabaseName("IX_webhook_deliveries_processing");
        builder.HasOne<Tenant>().WithMany().HasForeignKey(delivery => delivery.ResolvedTenantId).OnDelete(DeleteBehavior.SetNull);
    }
}
