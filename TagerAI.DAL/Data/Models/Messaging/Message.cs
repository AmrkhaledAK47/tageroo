using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.Models;

public class Message : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid ConversationId { get; set; }

    public string SenderType { get; set; } = MessageSenderTypes.Customer;

    public Guid? SenderId { get; set; }

    public string? ChannelMessageId { get; set; }

    public Guid? ClientMessageId { get; set; }

    public string Content { get; set; } = null!;

    public string ContentType { get; set; } = MessageContentTypes.Text;

    public bool AiGenerated { get; set; }

    public string DeliveryStatus { get; set; } = MessageDeliveryStatuses.Pending;

    public string? LastError { get; set; }

    public string? Metadata { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Conversation Conversation { get; set; } = null!;

    public ApplicationUser? Sender { get; set; }

    public ICollection<Attachment> Attachments { get; set; } = new HashSet<Attachment>();

    public ICollection<MessageProductAttachment> ProductAttachments { get; set; } = new HashSet<MessageProductAttachment>();

    public ICollection<MessageDispatch> Dispatches { get; set; } = new HashSet<MessageDispatch>();
}
