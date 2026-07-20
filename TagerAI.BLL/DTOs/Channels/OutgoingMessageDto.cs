namespace TagerAI.BLL.DTOs.Channels;

public class OutgoingMessageDto
{
    public string RecipientExternalId { get; set; } = null!;

    public string Kind { get; set; } = null!;

    public string? Content { get; set; }

    public IReadOnlyList<OutgoingProductCardDto> ProductCards { get; set; } = [];
}

public sealed class OutgoingProductCardDto
{
    public string Title { get; init; } = null!;
    public string Subtitle { get; init; } = null!;
    public string ImageUrl { get; init; } = null!;
    public string ProductUrl { get; init; } = null!;
    public string ButtonTitle { get; init; } = null!;
}
