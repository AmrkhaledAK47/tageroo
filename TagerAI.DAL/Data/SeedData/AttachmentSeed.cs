using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class AttachmentSeed
{
    public static readonly Attachment[] Data =
    [
        Attachment("att-a-1", "tenant-a", "a-conv-1-msg-4", MessageContentTypes.Image, "https://cdn.tagerai.local/demo/black-dress.jpg", "image/jpeg", 248120, "{\"width\":1200,\"height\":1600}"),
        Attachment("att-a-2", "tenant-a", "a-conv-4-msg-3", MessageContentTypes.Video, "https://cdn.tagerai.local/demo/review.mp4", "video/mp4", 1812000, "{\"duration_seconds\":12,\"width\":720,\"height\":1280}")
    ];

    private static Attachment Attachment(string id, string tenant, string message, string type, string url, string mime, int fileSize, string metadata) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        MessageId = SeedIds.Id(message),
        Type = type,
        Url = url,
        MimeType = mime,
        FileSize = fileSize,
        Metadata = metadata,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt
    };
}
