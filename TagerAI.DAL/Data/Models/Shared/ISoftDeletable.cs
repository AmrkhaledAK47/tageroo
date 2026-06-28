namespace TagerAI.DAL.Data.Models;

public interface ISoftDeletable
{
    DateTimeOffset? DeletedAt { get; set; }
}
