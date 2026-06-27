using System.ComponentModel.DataAnnotations;

namespace TagerAI.DAL.Data.Models;

public class Tenant : IAuditableEntity
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Plan { get; set; } = "starter";

    [MaxLength(100)]
    public string? BusinessType { get; set; }

    public string? Settings { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }


    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}
