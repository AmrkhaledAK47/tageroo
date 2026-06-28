namespace TagerAI.DAL.Data.Models;

public class Attachment : ITenantScoped, IHasTimestamps
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid MessageId { get; set; }

    public string Type { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string? MimeType { get; set; }

    public int? FileSize { get; set; }

    public string? Metadata { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Message Message { get; set; } = null!;
}
