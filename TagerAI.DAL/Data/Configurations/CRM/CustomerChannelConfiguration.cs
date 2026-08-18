using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.CRM;

public class CustomerChannelConfiguration : IEntityTypeConfiguration<CustomerChannel>
{
    public void Configure(EntityTypeBuilder<CustomerChannel> builder)
    {
        builder.ToTable("customer_channels");
        builder.HasKey(channel => channel.Id);
        builder.Property(channel => channel.Id).HasColumnName("id");
        builder.Property(channel => channel.TenantId).HasColumnName("tenant_id");
        builder.Property(channel => channel.CustomerId).HasColumnName("customer_id");
        builder.Property(channel => channel.ChannelType).HasColumnName("channel_type").HasMaxLength(50).IsRequired();
        builder.Property(channel => channel.ExternalChannelId).HasColumnName("external_channel_id").HasMaxLength(255).IsRequired();
        builder.Property(channel => channel.Username).HasColumnName("username").HasMaxLength(255);
        builder.Property(channel => channel.ProfilePictureUrl).HasColumnName("profile_picture_url").HasMaxLength(2048);
        builder.Property(channel => channel.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.HasIndex(channel => channel.TenantId).HasDatabaseName("IX_customer_channels_tenant_id");
        builder.HasIndex(channel => new { channel.TenantId, channel.ChannelType, channel.ExternalChannelId }).IsUnique().HasDatabaseName("IX_customer_channels_tenant_channel_external");
        builder.HasOne(channel => channel.Tenant).WithMany().HasForeignKey(channel => channel.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(channel => channel.Customer).WithMany(customer => customer.Channels).HasForeignKey(channel => channel.CustomerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", channel => channel.Customer.DeletedAt == null);
        builder.HasData(CustomerChannelSeed.Data);
    }
}
