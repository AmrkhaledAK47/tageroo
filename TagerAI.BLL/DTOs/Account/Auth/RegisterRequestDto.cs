using System.ComponentModel.DataAnnotations;

namespace TagerAI.BLL.DTOs.Account.Auth;

public class RegisterRequestDto
{
    [Required]
    [MinLength(2)]
    public required string Name { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [MinLength(8)]
    public required string Password { get; set; }

    public string? PhoneNumber { get; set; }

    [Required]
    [MinLength(2)]
    [MaxLength(255)]
    public required string StoreName { get; set; }   // → tenants.store_name

    [Required]
    [MinLength(2)]
    [MaxLength(100)]
    [RegularExpression("^[a-z0-9-]+$", ErrorMessage = "Slug must be lowercase letters, numbers, and hyphens only.")]
    public required string Slug { get; set; }        // → tenants.slug (UNIQUE)
}
