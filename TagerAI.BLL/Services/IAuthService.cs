using TagerAI.BLL.DTOs.Account.Auth;
using TagerAI.Common.GeneralResult;
namespace TagerAI.BLL.Services;

public interface IAuthService
{
    Task<GeneralResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto);
    Task<GeneralResult<AuthResponseDto>> LoginAsync(LoginRequestDto dto);
    Task<GeneralResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDTO dto);
    Task<GeneralResult<bool>> ForgotPasswordAsync(ForgotPasswordDTO dto);
    Task<GeneralResult<bool>> ResetPasswordAsync(ResetPasswordDTO dto);
    Task<GeneralResult<bool>> LogoutAsync(RefreshTokenDTO dto);
    Task<GeneralResult<bool>> ConfirmEmailAsync(string userId, string token);
}
