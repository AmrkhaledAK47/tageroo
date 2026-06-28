using TagerAI.DAL.Data.Models.CRM.Enums;

namespace TagerAI.DAL.Data.Models;

public class CustomerTagRelation : ITenantScoped
{
    public Guid CustomerId { get; set; }

    public Guid TenantId { get; set; }

    public Guid TagId { get; set; }

    public string Source { get; set; } = CustomerTagSources.Manual;

    public decimal? AiConfidence { get; set; }

    public DateTimeOffset AppliedAt { get; set; }

    public Customer Customer { get; set; } = null!;

    public CustomerTag Tag { get; set; } = null!;

    public Tenant Tenant { get; set; } = null!;
}
