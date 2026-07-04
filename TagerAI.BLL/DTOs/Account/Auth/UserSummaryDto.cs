namespace TagerAI.BLL.DTOs.Account.Auth;

public class UserSummaryDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string PlatformRole { get; set; }
    public Guid? TenantId { get; set; }
    public string[]? TenantRoles { get; set; } = null; 
}
