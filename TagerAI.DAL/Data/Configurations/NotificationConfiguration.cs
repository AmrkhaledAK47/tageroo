using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations
{
    public class NotificationConfiguration
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(e => e.TenantId)
                .IsRequired();

            builder.Property(e => e.UserId)
                .IsRequired();

            builder.Property(e => e.Type)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(e => e.Message)
                .IsRequired()
                .HasColumnType("text");

            builder.Property(e => e.EntityType)
                .HasMaxLength(50);

            builder.Property(e => e.IsRead)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            // No UpdatedAt — notifications are write-once

            // Indexes
            builder.HasIndex(e => e.TenantId);

            builder.HasIndex(e => new { e.TenantId, e.UserId, e.IsRead });

            // Relationships
            builder.HasOne(e => e.Tenant)
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
