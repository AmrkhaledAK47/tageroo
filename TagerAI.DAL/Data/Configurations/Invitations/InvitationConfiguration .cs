using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models.Invitation;

namespace TagerAI.DAL.Data.Configurations.Invitations
{
    public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
    {
        public void Configure(EntityTypeBuilder<Invitation> builder)
        {
            builder.ToTable("Invitations");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Email)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(i => i.Role)          // ✅ just configure it as a plain column
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(i => i.TokenHash)
                .IsRequired()
                .HasMaxLength(128);

            builder.HasIndex(i => new { i.TenantId, i.Email, i.Status });
            builder.HasIndex(i => i.TokenHash).IsUnique();

            builder.HasOne(i => i.Tenant)
                .WithMany()
                .HasForeignKey(i => i.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(i => i.InvitedByUser)
                .WithMany()
                .HasForeignKey(i => i.InvitedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.AcceptedByUser)
                .WithMany()
                .HasForeignKey(i => i.AcceptedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(user => user.DeletedAt).HasColumnName("deleted_at").HasColumnType("timestamp with time zone");
            builder.Property(user => user.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
            builder.Property(user => user.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
            builder.HasQueryFilter("SoftDelete", user => user.DeletedAt == null);
        }


    }
}
