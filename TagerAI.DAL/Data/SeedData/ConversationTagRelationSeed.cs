using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class ConversationTagRelationSeed
{
    public static readonly List<ConversationTagRelation> Data;

    static ConversationTagRelationSeed()
    {
        Data = new List<ConversationTagRelation>();

        var fixedDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var conversations = ConversationSeed.Data;

        for (int i = 0; i < conversations.Count; i++)
        {
            var conv = conversations[i];
            var isTenant1 = conv.TenantId == TenantSeed.Tenant1Id;

            if (isTenant1)
            {
                if (i % 3 == 0)
                {
                    Data.Add(new ConversationTagRelation
                    {
                        ConversationId = conv.Id,
                        TenantId = TenantSeed.Tenant1Id,
                        TagId = ConversationTagSeed.T1TagSizing,
                        Source = ConversationTagSources.Ai,
                        AiConfidence = 0.880m,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 3 == 1)
                {
                    Data.Add(new ConversationTagRelation
                    {
                        ConversationId = conv.Id,
                        TenantId = TenantSeed.Tenant1Id,
                        TagId = ConversationTagSeed.T1TagDelivery,
                        Source = ConversationTagSources.Manual,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 3 == 2)
                {
                    Data.Add(new ConversationTagRelation
                    {
                        ConversationId = conv.Id,
                        TenantId = TenantSeed.Tenant1Id,
                        TagId = ConversationTagSeed.T1TagOrder,
                        Source = ConversationTagSources.Ai,
                        AiConfidence = 0.960m,
                        AppliedAt = fixedDate
                    });
                }
            }
            else // Tenant 2
            {
                if (i % 3 == 0)
                {
                    Data.Add(new ConversationTagRelation
                    {
                        ConversationId = conv.Id,
                        TenantId = TenantSeed.Tenant2Id,
                        TagId = ConversationTagSeed.T2TagPrice,
                        Source = ConversationTagSources.Ai,
                        AiConfidence = 0.910m,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 3 == 1)
                {
                    Data.Add(new ConversationTagRelation
                    {
                        ConversationId = conv.Id,
                        TenantId = TenantSeed.Tenant2Id,
                        TagId = ConversationTagSeed.T2TagProduct,
                        Source = ConversationTagSources.Manual,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 3 == 2)
                {
                    Data.Add(new ConversationTagRelation
                    {
                        ConversationId = conv.Id,
                        TenantId = TenantSeed.Tenant2Id,
                        TagId = ConversationTagSeed.T2TagOrder,
                        Source = ConversationTagSources.Ai,
                        AiConfidence = 0.940m,
                        AppliedAt = fixedDate
                    });
                }
            }
        }
    }
}
