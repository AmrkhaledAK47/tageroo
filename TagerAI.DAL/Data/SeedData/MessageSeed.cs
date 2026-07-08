using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class MessageSeed
{
    public static readonly List<Message> Data;

    static MessageSeed()
    {
        Data = new List<Message>();

        var conversations = ConversationSeed.Data;

        // Dialogue Templates
        var t1Dialogues = new[]
        {
            (Sender: MessageSenderTypes.Customer, Text: "Hi! Do you have the Classic Crewneck Tee in black?"),
            (Sender: MessageSenderTypes.Ai, Text: "Hello! Yes, the Classic Crewneck Tee in Black is currently in stock in sizes S, M, L, and XL."),
            (Sender: MessageSenderTypes.Customer, Text: "Great! I am looking for size L. Is the fit tight?"),
            (Sender: MessageSenderTypes.Agent, Text: "Hello! It has standard fitting. If you prefer a loose look, we suggest sizing up to XL."),
            (Sender: MessageSenderTypes.Customer, Text: "Awesome, I'll go with L. What is the price?"),
            (Sender: MessageSenderTypes.Ai, Text: "The price for size L is $19.99. Would you like me to help you place an order?"),
            (Sender: MessageSenderTypes.Customer, Text: "Yes please, how can I place the order?"),
            (Sender: MessageSenderTypes.Agent, Text: "I can take your name, phone, and address right here to place it manually for you!"),
            (Sender: MessageSenderTypes.Customer, Text: "Perfect, I want to purchase the Classic Crewneck Tee. Can you help me order it?"),
            (Sender: MessageSenderTypes.Ai, Text: "Thank you! An agent will confirm your details shortly to finish the order.")
        };

        var t2Dialogues = new[]
        {
            (Sender: MessageSenderTypes.Customer, Text: "Hello, is the Silver Pendant Necklace real sterling silver?"),
            (Sender: MessageSenderTypes.Ai, Text: "Hello! Yes, our Silver Pendant Necklace is made of 925 Sterling Silver, which is hypoallergenic and highly durable."),
            (Sender: MessageSenderTypes.Customer, Text: "Nice! Does it come with a gift box?"),
            (Sender: MessageSenderTypes.Agent, Text: "Hi there! Yes, all our necklaces are packaged in a premium velvet drawer box, perfect for gifting."),
            (Sender: MessageSenderTypes.Customer, Text: "Perfect, I want to buy it along with a Minimalist Gold Chain."),
            (Sender: MessageSenderTypes.Ai, Text: "Excellent choice! The Silver Pendant Necklace is $34.99 and the Minimalist Gold Chain is $29.99. Total would be $64.98."),
            (Sender: MessageSenderTypes.Customer, Text: "Can I get delivery to Irbid?"),
            (Sender: MessageSenderTypes.Agent, Text: "Absolutely! Shipping to Irbid takes 24-48 hours. Let us know if you need anything else!"),
            (Sender: MessageSenderTypes.Customer, Text: "Thank you for the help with the watch. I am all set!"),
            (Sender: MessageSenderTypes.Ai, Text: "You are very welcome! We are always here to help you shine!")
        };

        for (int i = 0; i < conversations.Count; i++)
        {
            var conv = conversations[i];
            var isTenant1 = conv.TenantId == TenantSeed.Tenant1Id;
            var dialogue = isTenant1 ? t1Dialogues : t2Dialogues;
            var baseTime = conv.LastMessageAt ?? new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

            for (int msgIndex = 0; msgIndex < dialogue.Length; msgIndex++)
            {
                var turn = dialogue[msgIndex];
                var messageId = DeterministicGuid.Create($"msg-{conv.Id}-{msgIndex}");

                Guid? senderId = null;
                if (turn.Sender == MessageSenderTypes.Agent)
                {
                    senderId = conv.AssignedTo;
                }

                var msgTime = baseTime.AddMinutes(-30 + (msgIndex * 3));

                Data.Add(new Message
                {
                    Id = messageId,
                    TenantId = conv.TenantId,
                    ConversationId = conv.Id,
                    SenderType = turn.Sender,
                    SenderId = senderId,
                    ChannelMessageId = $"ig_msg_{conv.Id.ToString().Substring(0, 8)}_{msgIndex}",
                    Content = turn.Text,
                    ContentType = MessageContentTypes.Text,
                    AiGenerated = turn.Sender == MessageSenderTypes.Ai,
                    DeliveryStatus = MessageDeliveryStatuses.Read,
                    CreatedAt = msgTime
                });
            }
        }
    }
}
