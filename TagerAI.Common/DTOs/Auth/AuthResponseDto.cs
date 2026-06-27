namespace TagerAI.Common.DTOs.Auth;

public class AuthResponseDto
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
    public DateTime ExpiresAt { get; set; }
    public required UserSummaryDto User { get; set; }
}
