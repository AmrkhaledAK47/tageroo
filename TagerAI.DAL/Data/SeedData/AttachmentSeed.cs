using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class AttachmentSeed
{
    public static readonly List<Attachment> Data;

    static AttachmentSeed()
    {
        Data = new List<Attachment>();

        var messages = MessageSeed.Data;

        // Approximately 10% of messages have attachments
        var attachmentIndex = 0;
        var mimeTypes = new[] { "image/jpeg", "image/png", "application/pdf", "video/mp4" };
        var attachmentTypes = new[] { "image", "image", "document", "video" };

        for (int i = 0; i < messages.Count; i++)
        {
            var message = messages[i];

            // Attach 10% of messages
            if (i % 10 == 7)
            {
                var attachmentType = attachmentTypes[i % attachmentTypes.Length];
                var mimeType = mimeTypes[i % mimeTypes.Length];
                var fileSize = attachmentType switch
                {
                    "image" => 500000 + (i * 1000),
                    "document" => 250000 + (i * 500),
                    "video" => 2500000 + (i * 10000),
                    _ => 100000
                };

                Data.Add(new Attachment
                {
                    Id = DeterministicGuid.Create($"attachment-{message.Id}-{attachmentIndex}"),
                    TenantId = message.TenantId,
                    MessageId = message.Id,
                    Type = attachmentType,
                    Url = $"https://cdn.example.com/{attachmentType}/{message.Id.ToString().Substring(0, 8)}/{attachmentIndex}",
                    MimeType = mimeType,
                    FileSize = fileSize,
                    Metadata = null,
                    CreatedAt = message.CreatedAt,
                    UpdatedAt = message.CreatedAt
                });

                attachmentIndex++;
            }
        }
    }
}