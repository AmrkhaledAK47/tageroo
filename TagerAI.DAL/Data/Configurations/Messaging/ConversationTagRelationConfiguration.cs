using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public class ConversationTagRelationConfiguration : IEntityTypeConfiguration<ConversationTagRelation>
{
    public void Configure(EntityTypeBuilder<ConversationTagRelation> builder)
    {
        builder.ToTable("conversation_tag_relations");
        builder.HasKey(relation => new { relation.ConversationId, relation.TagId });
        builder.Property(relation => relation.ConversationId).HasColumnName("conversation_id");
        builder.Property(relation => relation.TagId).HasColumnName("tag_id");
        builder.Property(relation => relation.TenantId).HasColumnName("tenant_id");
        builder.Property(relation => relation.Source).HasColumnName("source").HasMaxLength(50).HasDefaultValue(ConversationTagSources.Manual).IsRequired();
        builder.Property(relation => relation.AiConfidence).HasColumnName("ai_confidence").HasColumnType("numeric(4,3)");
        builder.Property(relation => relation.AppliedAt).HasColumnName("applied_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        builder.HasIndex(relation => relation.TenantId).HasDatabaseName("IX_conversation_tag_relations_tenant_id");
        builder.HasOne(relation => relation.Conversation).WithMany(conversation => conversation.TagRelations).HasForeignKey(relation => relation.ConversationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(relation => relation.Tag).WithMany(tag => tag.ConversationRelations).HasForeignKey(relation => relation.TagId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(relation => relation.Tenant).WithMany().HasForeignKey(relation => relation.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", relation => relation.Conversation.DeletedAt == null && relation.Tag.DeletedAt == null);
        builder.HasData(ConversationTagRelationSeed.Data);
    }
}
