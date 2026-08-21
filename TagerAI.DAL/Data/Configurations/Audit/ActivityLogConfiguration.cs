using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Audit;

public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        builder.ToTable("activity_logs");
        builder.HasKey(activityLog => activityLog.Id);

        builder.Property(activityLog => activityLog.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(activityLog => activityLog.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(activityLog => activityLog.UserId)
            .HasColumnName("user_id");

        builder.Property(activityLog => activityLog.Action)
            .HasColumnName("action")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(activityLog => activityLog.EntityType)
            .HasColumnName("entity_type")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(activityLog => activityLog.EntityId)
            .HasColumnName("entity_id");

        builder.Property(activityLog => activityLog.Metadata)
            .HasColumnName("metadata")
            .HasColumnType("jsonb");

        builder.Property(activityLog => activityLog.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .IsRequired();

        builder.HasIndex(activityLog => activityLog.TenantId)
            .HasDatabaseName("IX_activity_logs_tenant_id");

        builder.HasIndex(activityLog => new { activityLog.TenantId, activityLog.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("IX_activity_logs_tenant_created_at");

        builder.HasIndex(activityLog => new { activityLog.TenantId, activityLog.EntityType, activityLog.EntityId })
            .HasDatabaseName("IX_activity_logs_tenant_entity");

        builder.HasIndex(activityLog => new { activityLog.TenantId, activityLog.UserId, activityLog.CreatedAt })
            .IsDescending(false, false, true)
            .HasDatabaseName("IX_activity_logs_tenant_user_created_at");

        builder.HasOne(activityLog => activityLog.Tenant)
            .WithMany()
            .HasForeignKey(activityLog => activityLog.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(activityLog => activityLog.User)
            .WithMany()
            .HasForeignKey(activityLog => activityLog.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasData(ActivityLogSeed.Data);
    }
}
