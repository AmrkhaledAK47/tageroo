using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public class ChannelConfiguration : IEntityTypeConfiguration<Channel>
{
    public void Configure(EntityTypeBuilder<Channel> builder)
    {
        builder.ToTable("channels");
        builder.HasKey(channel => channel.Id);
        builder.Property(channel => channel.Id).HasColumnName("id");
        builder.Property(channel => channel.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(channel => channel.Type).HasColumnName("type").HasMaxLength(50).IsRequired();
        builder.Property(channel => channel.ExternalAccountId).HasColumnName("external_account_id").HasMaxLength(255).IsRequired();
        builder.Property(channel => channel.DisplayName).HasColumnName("display_name").HasMaxLength(255);
        builder.Property(channel => channel.AccessToken).HasColumnName("access_token").HasColumnType("text").IsRequired();
        builder.Property(channel => channel.RefreshToken).HasColumnName("refresh_token").HasColumnType("text");
        builder.Property(channel => channel.TokenExpiresAt).HasColumnName("token_expires_at").HasColumnType("timestamp with time zone");
        builder.Property(channel => channel.Status).HasColumnName("status").HasMaxLength(50).HasDefaultValue(ChannelStatuses.Connected).IsRequired();
        builder.Property(channel => channel.DeletedAt).HasColumnName("deleted_at").HasColumnType("timestamp with time zone");
        builder.ConfigureAudit();
        builder.HasIndex(channel => channel.TenantId).HasDatabaseName("IX_channels_tenant_id");
        builder.HasIndex(channel => new { channel.Type, channel.ExternalAccountId })
            .IsUnique()
            .HasFilter("deleted_at IS NULL")
            .HasDatabaseName("UX_channels_type_external_account_active");
        builder.HasOne(channel => channel.Tenant).WithMany(tenant => tenant.Channels).HasForeignKey(channel => channel.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", channel => channel.DeletedAt == null);
        builder.HasData(ChannelSeed.Data);
    }
}
