using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public class ChannelOAuthStateConfiguration : IEntityTypeConfiguration<ChannelOAuthState>
{
    public void Configure(EntityTypeBuilder<ChannelOAuthState> builder)
    {
        builder.ToTable("channel_oauth_states");
        builder.HasKey(state => state.Id);
        builder.Property(state => state.Provider).HasMaxLength(50).IsRequired();
        builder.Property(state => state.StateHash).HasMaxLength(64).IsRequired();
        builder.Property(state => state.ExpiresAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(state => state.ConsumedAt).HasColumnType("timestamp with time zone");
        builder.Property(state => state.CreatedAt).HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.HasIndex(state => state.StateHash).IsUnique().HasDatabaseName("UX_channel_oauth_states_state_hash");
        builder.HasIndex(state => new { state.TenantId, state.Provider, state.ExpiresAt }).HasDatabaseName("IX_channel_oauth_states_tenant_provider_expires");
        builder.HasOne<Tenant>().WithMany().HasForeignKey(state => state.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(state => state.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
