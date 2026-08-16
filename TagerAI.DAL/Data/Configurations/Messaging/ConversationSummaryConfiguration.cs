using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models.Messaging;

namespace TagerAI.DAL.Data.Configurations.Messaging
{
    public class ConversationSummaryConfiguration : IEntityTypeConfiguration<ConversationSummary>
    {
        public void Configure(EntityTypeBuilder<ConversationSummary> builder)
        {
            builder.ToTable("conversation_summaries");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id");
            builder.Property(x => x.TenantId).HasColumnName("tenant_id");
            builder.Property(x => x.ConversationId).HasColumnName("conversation_id");
            builder.Property(x => x.Summary).HasColumnName("summary").HasColumnType("text").IsRequired();

            builder.ConfigureTimestamps(); // Tier-1 only — no ConfigureAudit here

            builder.HasIndex(x => x.ConversationId)
                .IsUnique()
                .HasDatabaseName("UX_conversation_summaries_conversation_id");

            builder.HasOne(x => x.Conversation)
                .WithMany()
                .HasForeignKey(x => x.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}