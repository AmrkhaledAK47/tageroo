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

    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();

    //todo: Uncomment these lines when the related entities are implemented
    
    // public ICollection<Customer> Customers { get; } = new HashSet<Customer>();
    // public ICollection<Conversation> Conversations { get; } = new HashSet<Conversation>();
    public ICollection<Order> Orders { get; } = new HashSet<Order>();
    public ICollection<Product> Products { get; } = new HashSet<Product>();

    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

}
