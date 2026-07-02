namespace TagerAI.BLL.DTOs.Account;

public class AuthResultDTO
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    //amr

    public DateTimeOffset ExpiresAt { get; set; }

    public UserProfileDTO User { get; set; } = new();
}
