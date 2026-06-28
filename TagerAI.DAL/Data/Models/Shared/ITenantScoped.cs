namespace TagerAI.DAL.Data.Models;

public interface ITenantScoped
{
    Guid TenantId { get; set; }
}
