namespace TagerAI.BLL.DTOs.Account.Auth;

public class AuthResponseDto
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public required UserSummaryDto User { get; set; }
}
