using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ConversationSeed
{
    public static readonly Conversation[] Data =
    [
        Conv("a-conv-1", "tenant-a", "a-cust-1", "a-channel", "ig_thread_a_001", "Nourhan Ali", "@nourhan_x", ConversationStatuses.Open, "a-agent-1", 0, "تمام هطلب واحد على مدينة نصر", T(15), null),
        Conv("a-conv-2", "tenant-a", "a-cust-2", "a-channel", "ig_thread_a_002", "Menna Samir", "@menna_shops", ConversationStatuses.Open, null, 9, "ممكن رقم الموبايل؟", T(35), null),
        Conv("a-conv-3", "tenant-a", "a-cust-3", "a-channel", "ig_thread_a_003", "Aya Gamal", "@aya.g", ConversationStatuses.Snoozed, "a-agent-1", 1, "تمام هنفكرك بكرة.", T(49), null),
        Conv("a-conv-4", "tenant-a", "a-cust-4", "a-channel", "ig_thread_a_004", "Dina Adel", "@dina_alex", ConversationStatuses.Resolved, "a-owner", 0, "اللون تحفة", T(69), null),
        Conv("a-conv-5", "tenant-a", "a-cust-1", "a-channel", "ig_thread_a_005", "Nourhan Ali", "@nourhan_x", ConversationStatuses.Open, null, 0, "hidden thread", T(83), SeedIds.DeletedAt),
        Conv("b-conv-1", "tenant-b", "b-cust-1", "b-channel", "ig_thread_b_001", "Karim Salah", "@karim.streetwear", ConversationStatuses.Open, "b-agent", 3, "الرسالة دي فشلت", T(109), null),
        Conv("b-conv-2", "tenant-b", "b-cust-2", "b-channel", "ig_thread_b_002", "Youssef Hany", "@youssef_h", ConversationStatuses.Resolved, null, 0, "خلاص confirmed", T(126), null),
        Conv("b-conv-3", "tenant-b", "b-cust-3", "b-channel", "ig_thread_b_003", "Malak Omar", "@malak.fit", ConversationStatuses.Snoozed, "b-agent", 1, "تمام", T(146), null)
    ];

    private static Conversation Conv(string id, string tenant, string customer, string channel, string thread, string name, string handle, string status, string? assignedTo, int unread, string preview, DateTimeOffset lastAt, DateTimeOffset? deletedAt) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        CustomerId = SeedIds.Id(customer),
        ChannelId = SeedIds.Id(channel),
        ChannelType = ChannelTypes.Instagram,
        InstagramThreadId = thread,
        CustomerName = name,
        CustomerChannelHandle = handle,
        UnreadCount = unread,
        LastMessagePreview = preview,
        LastMessageAt = lastAt,
        Status = status,
        AssignedTo = assignedTo is null ? null : SeedIds.Id(assignedTo),
        DeletedAt = deletedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt
    };

    private static DateTimeOffset T(int minutes) => SeedIds.CreatedAt.AddHours(6).AddMinutes(minutes);
}
