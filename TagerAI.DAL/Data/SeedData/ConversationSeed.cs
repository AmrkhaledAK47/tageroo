using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ConversationSeed
{
    public static readonly List<Conversation> Data;

    static ConversationSeed()
    {
        Data = new List<Conversation>();

        var customers = CustomerSeed.Data;

        for (int i = 0; i < customers.Count; i++)
        {
            var customer = customers[i];
            var isTenant1 = customer.TenantId == TenantSeed.Tenant1Id;
            var channelId = isTenant1 ? ChannelSeed.T1InstagramChannelId : ChannelSeed.T2InstagramChannelId;

            var username = customer.Name != null 
                ? customer.Name.ToLower().Replace(" ", "_").Replace("-", "") 
                : $"user_{customer.Id.ToString().Substring(0, 8)}";

            var assignedAgent = isTenant1
                ? (i % 2 == 0 ? UserSeed.T1Agent1Id : UserSeed.T1Agent2Id)
                : (i % 2 == 0 ? UserSeed.T2Agent1Id : UserSeed.T2Agent2Id);

            var unreadCount = (i % 8 == 0) ? 2 : 0;
            var status = (i % 6 == 0) ? ConversationStatuses.Resolved : ConversationStatuses.Open;

            var lastMsgText = isTenant1 
                ? "Perfect, I want to purchase the Classic Crewneck Tee. Can you help me order it?" 
                : "Thank you for the help with the watch. I am all set!";

            var lastMsgTime = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero).AddHours(i);

            Data.Add(new Conversation
            {
                Id = DeterministicGuid.Create($"conv-{customer.Id}"),
                TenantId = customer.TenantId,
                CustomerId = customer.Id,
                ChannelId = channelId,
                ChannelType = ChannelTypes.Instagram,
                InstagramThreadId = $"thread_ig_{username}",
                CustomerName = customer.Name,
                CustomerChannelHandle = username,
                UnreadCount = unreadCount,
                LastMessagePreview = lastMsgText,
                LastMessageAt = lastMsgTime,
                Status = status,
                AssignedTo = assignedAgent,
                CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                UpdatedAt = lastMsgTime
            });
        }
    }
}
