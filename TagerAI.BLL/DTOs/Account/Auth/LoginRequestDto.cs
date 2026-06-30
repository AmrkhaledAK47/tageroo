using System.ComponentModel.DataAnnotations;

namespace TagerAI.BLL.DTOs.Account.Auth;

public class LoginRequestDto
{
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }
    public Guid? TenantId { get; set; } = null; // ← لو null = أول tenant

}
