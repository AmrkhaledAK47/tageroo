using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Configurations.Messaging;

public sealed class MessageDispatchConfiguration : IEntityTypeConfiguration<MessageDispatch>
{
    public void Configure(EntityTypeBuilder<MessageDispatch> builder)
    {
        builder.ToTable("message_dispatches");
        builder.HasKey(dispatch => dispatch.Id);
        builder.Property(dispatch => dispatch.Kind).HasMaxLength(50).IsRequired();
        builder.Property(dispatch => dispatch.ProviderMessageId).HasMaxLength(255);
        builder.Property(dispatch => dispatch.Status)
            .HasMaxLength(50)
            .HasDefaultValue(MessageDeliveryStatuses.Pending)
            .IsRequired();
        builder.Property(dispatch => dispatch.LastError).HasColumnType("text");
        builder.ConfigureTimestamps();
        builder.HasIndex(dispatch => new { dispatch.TenantId, dispatch.MessageId, dispatch.Kind })
            .IsUnique()
            .HasDatabaseName("UX_message_dispatches_message_kind");
        builder.HasIndex(dispatch => new { dispatch.TenantId, dispatch.ProviderMessageId })
            .HasFilter("provider_message_id IS NOT NULL")
            .HasDatabaseName("IX_message_dispatches_provider_message");
        builder.HasOne(dispatch => dispatch.Message)
            .WithMany(message => message.Dispatches)
            .HasForeignKey(dispatch => dispatch.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
