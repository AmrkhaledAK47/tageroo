using System.ComponentModel.DataAnnotations;

namespace TagerAI.Common.DTOs.Auth;

public class RegisterRequestDto
{
    [Required]
    [MinLength(2)]
    public required string Name { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [MinLength(4)]
    public required string Password { get; set; }

    public string? PhoneNumber { get; set; }
}
