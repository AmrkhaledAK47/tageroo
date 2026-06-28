namespace TagerAI.DAL.Data.Models;

public interface IAuditableEntity : IHasTimestamps
{
    Guid? CreatedBy { get; set; }

    Guid? UpdatedBy { get; set; }
}
