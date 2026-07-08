namespace TagerAI.BLL.DTOs.Channels;

public class SendMessageResultDto
{
    public bool Success { get; set; }

    public string? ExternalMessageId { get; set; }

    public string? ErrorMessage { get; set; }

    public bool ShouldRetry { get; set; }
}
