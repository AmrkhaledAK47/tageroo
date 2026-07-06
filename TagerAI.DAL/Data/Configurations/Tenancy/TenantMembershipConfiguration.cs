using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Tenancy;

public class TenantMembershipConfiguration : IEntityTypeConfiguration<TenantMembership>
{
    public void Configure(EntityTypeBuilder<TenantMembership> builder)
    {
        builder.ToTable("tenant_memberships");
        builder.HasKey(membership => membership.Id);
        builder.Property(membership => membership.Id).HasColumnName("id");
        builder.Property(membership => membership.TenantId).HasColumnName("tenant_id");
        builder.Property(membership => membership.UserId).HasColumnName("user_id");
        builder.Property(membership => membership.Role).HasColumnName("role").HasMaxLength(50).IsRequired();
        builder.Property(membership => membership.Status).HasColumnName("status").HasMaxLength(50).HasDefaultValue(MembershipStatuses.Active).IsRequired();
        builder.Property(membership => membership.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.Property(membership => membership.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.Property(membership => membership.CreatedBy).HasColumnName("created_by");
        builder.Property(membership => membership.UpdatedBy).HasColumnName("updated_by");
        builder.HasIndex(membership => membership.TenantId).HasDatabaseName("IX_tenant_memberships_tenant_id");
        builder.HasIndex(membership => new { membership.TenantId, membership.UserId }).IsUnique().HasDatabaseName("IX_tenant_memberships_tenant_user");
        builder.HasOne(membership => membership.Tenant).WithMany(tenant => tenant.Memberships).HasForeignKey(membership => membership.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(membership => membership.User).WithMany(user => user.Memberships).HasForeignKey(membership => membership.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(membership => membership.CreatedBy).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(membership => membership.UpdatedBy).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter("SoftDelete", membership => membership.User.DeletedAt == null);
        builder.HasData(TenantMembershipSeed.Data);
    }
}
