using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.Configurations
{
    public class OrderConfiguration: IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(e => e.TenantId)
                .IsRequired();

            builder.Property(e => e.CustomerId)
                .IsRequired();

            builder.Property(e => e.OrderNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.CurrentState)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("received");

            builder.Property(e => e.TotalAmount)
                .IsRequired()
                .HasColumnType("numeric(10,2)");

            builder.Property(e => e.Phone)
                .HasMaxLength(50);

            builder.Property(e => e.ShippingAddress)
                .HasColumnType("text");

            builder.Property(e => e.City)
                .HasMaxLength(100);

            builder.Property(e => e.SpecialInstructions)
                .HasColumnType("text");

            builder.Property(e => e.SourceType)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("manual");

            builder.Property(e => e.ConfirmedByAi)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(e => e.ConfirmationSent)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            builder.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()");

            // Indexes
            builder.HasIndex(e => new { e.TenantId, e.OrderNumber })
                .IsUnique();

            builder.HasIndex(e => new { e.TenantId, e.CurrentState });

            builder.HasIndex(e => new { e.TenantId, e.CustomerId });

            // Relationships
            builder.HasOne(e => e.Tenant)
                .WithMany(t => t.Orders)
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            //todo:will be added later
            //builder.HasOne(e => e.Customer)
            //    .WithMany(c => c.Orders)
            //    .HasForeignKey(e => e.CustomerId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne(e => e.Conversation)
            //    .WithMany(c => c.Orders)
            //    .HasForeignKey(e => e.ConversationId)
            //    .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.AssignedToUser)
                .WithMany()
                .HasForeignKey(e => e.AssignedTo)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.UpdatedByUser)
                .WithMany()
                .HasForeignKey(e => e.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
