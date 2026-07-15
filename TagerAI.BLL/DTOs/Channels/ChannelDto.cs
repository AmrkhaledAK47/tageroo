namespace TagerAI.BLL.DTOs.Channels;

public sealed class ChannelDto
{
    public Guid Id { get; init; }
    public string Type { get; init; } = null!;
    public string ExternalAccountId { get; init; } = null!;
    public string DisplayName { get; init; } = null!;
    public string Status { get; init; } = null!;
    public DateTimeOffset? TokenExpiresAt { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
