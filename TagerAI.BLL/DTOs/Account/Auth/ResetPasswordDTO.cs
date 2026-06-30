namespace TagerAI.BLL.DTOs.Account.Auth;

public class ResetPasswordDTO
{
    public string Email { get; set; } = string.Empty;

    public string ResetToken { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmNewPassword { get; set; } = string.Empty;
}
