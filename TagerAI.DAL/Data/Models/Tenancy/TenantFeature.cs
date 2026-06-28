namespace TagerAI.DAL.Data.Models;

public class TenantFeature : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string FeatureKey { get; set; } = null!;

    public bool IsEnabled { get; set; }

    public string? Metadata { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;
}
