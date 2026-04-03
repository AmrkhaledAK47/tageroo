namespace TagerAI.BLL.DTOs.Account;

public class RegisterDTO
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string TenantName { get; set; } = string.Empty;
}
