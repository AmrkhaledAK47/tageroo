using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class MessageSeed
{
    public static readonly Message[] Data =
    [
        Msg("a-conv-1-msg-1", "tenant-a", "a-conv-1", MessageSenderTypes.Customer, null, "عايزة الفستان الأسود مقاس M بكام؟", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(0)),
        Msg("a-conv-1-msg-2", "tenant-a", "a-conv-1", MessageSenderTypes.Agent, "a-agent-1", "الفستان الأسود 1450 جنيه ومتاح M.", MessageContentTypes.Text, false, MessageDeliveryStatuses.Delivered, T(3)),
        Msg("a-conv-1-msg-3", "tenant-a", "a-conv-1", MessageSenderTypes.Customer, null, "طب ينفع أشوف صورة؟", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(6)),
        Msg("a-conv-1-msg-4", "tenant-a", "a-conv-1", MessageSenderTypes.Agent, "a-agent-1", "[image]", MessageContentTypes.Image, false, MessageDeliveryStatuses.Delivered, T(9)),
        Msg("a-conv-1-msg-5", "tenant-a", "a-conv-1", MessageSenderTypes.Ai, null, "أكيد، وده اقتراح AI: المقاس M مناسب لو بتحبي regular fit.", MessageContentTypes.Text, true, MessageDeliveryStatuses.Delivered, T(12)),
        Msg("a-conv-1-msg-6", "tenant-a", "a-conv-1", MessageSenderTypes.Customer, null, "تمام هطلب واحد على مدينة نصر", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(15)),
        Msg("a-conv-2-msg-1", "tenant-a", "a-conv-2", MessageSenderTypes.Customer, null, "3ayza a3raf el sizes elly 3andak", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(20)),
        Msg("a-conv-2-msg-2", "tenant-a", "a-conv-2", MessageSenderTypes.Ai, null, "فيه S و M و L.", MessageContentTypes.Text, true, MessageDeliveryStatuses.Delivered, T(23)),
        Msg("a-conv-2-msg-3", "tenant-a", "a-conv-2", MessageSenderTypes.Customer, null, "el black dress", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(26)),
        Msg("a-conv-2-msg-4", "tenant-a", "a-conv-2", MessageSenderTypes.Customer, null, "w lw 2ata3ten?", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(29)),
        Msg("a-conv-2-msg-5", "tenant-a", "a-conv-2", MessageSenderTypes.Customer, null, "عايزاهم على الهرم", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(32)),
        Msg("a-conv-2-msg-6", "tenant-a", "a-conv-2", MessageSenderTypes.Agent, "a-agent-1", "ممكن رقم الموبايل؟", MessageContentTypes.Text, false, MessageDeliveryStatuses.Delivered, T(35)),
        Msg("a-conv-3-msg-1", "tenant-a", "a-conv-3", MessageSenderTypes.Customer, null, "فيه عبايات navy؟", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(40)),
        Msg("a-conv-3-msg-2", "tenant-a", "a-conv-3", MessageSenderTypes.Agent, "a-agent-1", "أيوه متاحة M و L.", MessageContentTypes.Text, false, MessageDeliveryStatuses.Delivered, T(43)),
        Msg("a-conv-3-msg-3", "tenant-a", "a-conv-3", MessageSenderTypes.Customer, null, "هفكر وارجعلكم بكرة", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(46)),
        Msg("a-conv-3-msg-4", "tenant-a", "a-conv-3", MessageSenderTypes.Agent, "a-agent-1", "تمام هنفكرك بكرة.", MessageContentTypes.Text, false, MessageDeliveryStatuses.Sent, T(49)),
        Msg("a-conv-4-msg-1", "tenant-a", "a-conv-4", MessageSenderTypes.Customer, null, "وصل الأوردر شكرا", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(60)),
        Msg("a-conv-4-msg-2", "tenant-a", "a-conv-4", MessageSenderTypes.Agent, "a-owner", "مبسوطين إنها عجبتك.", MessageContentTypes.Text, false, MessageDeliveryStatuses.Delivered, T(63)),
        Msg("a-conv-4-msg-3", "tenant-a", "a-conv-4", MessageSenderTypes.Customer, null, "[video]", MessageContentTypes.Video, false, MessageDeliveryStatuses.Read, T(66)),
        Msg("a-conv-4-msg-4", "tenant-a", "a-conv-4", MessageSenderTypes.Customer, null, "اللون تحفة", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(69)),
        Msg("a-conv-5-msg-1", "tenant-a", "a-conv-5", MessageSenderTypes.Customer, null, "test deleted conversation", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(80)),
        Msg("a-conv-5-msg-2", "tenant-a", "a-conv-5", MessageSenderTypes.Agent, "a-agent-1", "hidden thread", MessageContentTypes.Text, false, MessageDeliveryStatuses.Delivered, T(83)),
        Msg("b-conv-1-msg-1", "tenant-b", "b-conv-1", MessageSenderTypes.Customer, null, "el hoodie grey fe L?", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(100)),
        Msg("b-conv-1-msg-2", "tenant-b", "b-conv-1", MessageSenderTypes.Agent, "b-agent", "Yes متاح بس آخر قطعة.", MessageContentTypes.Text, false, MessageDeliveryStatuses.Delivered, T(103)),
        Msg("b-conv-1-msg-3", "tenant-b", "b-conv-1", MessageSenderTypes.Customer, null, "تمام احجزهولي", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(106)),
        Msg("b-conv-1-msg-4", "tenant-b", "b-conv-1", MessageSenderTypes.Agent, "b-agent", "الرسالة دي فشلت", MessageContentTypes.Text, false, MessageDeliveryStatuses.Failed, T(109)),
        Msg("b-conv-2-msg-1", "tenant-b", "b-conv-2", MessageSenderTypes.Customer, null, "عايز التيشيرت الأبيض", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(120)),
        Msg("b-conv-2-msg-2", "tenant-b", "b-conv-2", MessageSenderTypes.Agent, "b-agent", "متاح S و M.", MessageContentTypes.Text, false, MessageDeliveryStatuses.Delivered, T(123)),
        Msg("b-conv-2-msg-3", "tenant-b", "b-conv-2", MessageSenderTypes.Customer, null, "خلاص confirmed", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(126)),
        Msg("b-conv-3-msg-1", "tenant-b", "b-conv-3", MessageSenderTypes.Customer, null, "new drop emta?", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(140)),
        Msg("b-conv-3-msg-2", "tenant-b", "b-conv-3", MessageSenderTypes.Ai, null, "قريب جدا، هنبلغك أول ما ينزل.", MessageContentTypes.Text, true, MessageDeliveryStatuses.Pending, T(143)),
        Msg("b-conv-3-msg-3", "tenant-b", "b-conv-3", MessageSenderTypes.Customer, null, "تمام", MessageContentTypes.Text, false, MessageDeliveryStatuses.Read, T(146))
    ];

    private static Message Msg(string id, string tenant, string conversation, string senderType, string? senderId, string content, string contentType, bool aiGenerated, string status, DateTimeOffset createdAt) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        ConversationId = SeedIds.Id(conversation),
        SenderType = senderType,
        SenderId = senderId is null ? null : SeedIds.Id(senderId),
        ChannelMessageId = "demo_" + id,
        Content = content,
        ContentType = contentType,
        AiGenerated = aiGenerated,
        DeliveryStatus = status,
        Metadata = aiGenerated ? "{\"suggestion_id\":\"demo-ai\"}" : null,
        CreatedAt = createdAt
    };

    private static DateTimeOffset T(int minutes) => SeedIds.CreatedAt.AddHours(6).AddMinutes(minutes);
}
