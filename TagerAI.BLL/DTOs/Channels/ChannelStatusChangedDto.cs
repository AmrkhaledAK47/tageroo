namespace TagerAI.BLL.DTOs.Channels;

public sealed class ChannelStatusChangedDto
{
    public Guid ChannelId { get; init; }
    public string Status { get; init; } = null!;
}
