using TagerAI.BLL.DTOs.Account;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Managers.Account;

public interface IAccountManager
{
    Task<GeneralResult<AuthResultDTO>> RegisterAsync(RegisterDTO dto, CancellationToken cancellationToken = default);

    Task<GeneralResult<AuthResultDTO>> LoginAsync(LoginDTO dto, CancellationToken cancellationToken = default);

    Task<GeneralResult<AuthResultDTO>> RefreshTokenAsync(RefreshTokenDTO dto, CancellationToken cancellationToken = default);

    Task<GeneralResult<bool>> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task<GeneralResult<bool>> ForgotPasswordAsync(ForgotPasswordDTO dto, CancellationToken cancellationToken = default);

    Task<GeneralResult<bool>> ResetPasswordAsync(ResetPasswordDTO dto, CancellationToken cancellationToken = default);

    Task<GeneralResult<UserProfileDTO>> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
}
