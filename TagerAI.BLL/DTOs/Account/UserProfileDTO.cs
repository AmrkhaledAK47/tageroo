namespace TagerAI.BLL.DTOs.Account;

public class UserProfileDTO
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = [];

    public Guid TenantId { get; set; }
}
