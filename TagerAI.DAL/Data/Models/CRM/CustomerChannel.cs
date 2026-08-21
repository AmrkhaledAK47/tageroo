namespace TagerAI.DAL.Data.Models;

public class CustomerChannel : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid CustomerId { get; set; }

    public string ChannelType { get; set; } = null!;

    public string ExternalChannelId { get; set; } = null!;

    public string? Username { get; set; }

    public string? ProfilePictureUrl { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public Customer Customer { get; set; } = null!;
}
