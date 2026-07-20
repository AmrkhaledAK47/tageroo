using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Notifications;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications");
        builder.HasKey(notification => notification.Id);
        builder.Property(notification => notification.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(notification => notification.TenantId).HasColumnName("tenant_id");
        builder.Property(notification => notification.UserId).HasColumnName("user_id");
        builder.Property(notification => notification.Type).HasColumnName("type").HasMaxLength(100).IsRequired();
        builder.Property(notification => notification.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
        builder.Property(notification => notification.Message).HasColumnName("message").HasColumnType("text").IsRequired();
        builder.Property(notification => notification.EntityType).HasColumnName("entity_type").HasMaxLength(50);
        builder.Property(notification => notification.EntityId).HasColumnName("entity_id");
        builder.Property(notification => notification.IsRead).HasColumnName("is_read").HasDefaultValue(false);
        builder.Property(notification => notification.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.HasIndex(notification => notification.TenantId).HasDatabaseName("IX_notifications_tenant_id");
        builder.HasIndex(notification => new { notification.TenantId, notification.UserId, notification.IsRead }).HasDatabaseName("IX_notifications_tenant_user_is_read");
        builder.HasOne(notification => notification.Tenant).WithMany().HasForeignKey(notification => notification.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(notification => notification.User).WithMany(user => user.Notifications).HasForeignKey(notification => notification.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", notification => notification.User.DeletedAt == null);
        builder.HasData(NotificationSeed.Data);

       
        builder.Property<DateOnly>("NotificationDay")
            .HasColumnName("notification_day")
            .HasComputedColumnSql("((created_at AT TIME ZONE 'UTC')::date)", stored: true);

        
        builder.HasIndex("TenantId", "UserId", "Type", "EntityId", "NotificationDay")
            .IsUnique()
            .HasDatabaseName("IX_notifications_dedup");
    }
}