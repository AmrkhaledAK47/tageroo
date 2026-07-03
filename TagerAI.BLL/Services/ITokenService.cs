using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services;

public interface ITokenService
{
    Task<string> GenerateAccessTokenAsync(ApplicationUser user);
    Task<string> GenerateAccessTokenAsync(ApplicationUser user, Guid? tenantIdOverride = null);
}
