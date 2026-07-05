using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class ConversationTagSeed
{
    // Tenant 1 Conversation Tags
    public static readonly Guid T1TagSizing = DeterministicGuid.Create("t1-conv-tag-sizing");
    public static readonly Guid T1TagDelivery = DeterministicGuid.Create("t1-conv-tag-delivery");
    public static readonly Guid T1TagOrder = DeterministicGuid.Create("t1-conv-tag-order");

    // Tenant 2 Conversation Tags
    public static readonly Guid T2TagPrice = DeterministicGuid.Create("t2-conv-tag-price");
    public static readonly Guid T2TagProduct = DeterministicGuid.Create("t2-conv-tag-product");
    public static readonly Guid T2TagOrder = DeterministicGuid.Create("t2-conv-tag-order");

    public static readonly List<ConversationTag> Data = new()
    {
        // Tenant 1
        new ConversationTag
        {
            Id = T1TagSizing,
            TenantId = TenantSeed.Tenant1Id,
            Name = "Sizing Issue",
            Color = "#FD7E14", // Orange
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ConversationTag
        {
            Id = T1TagDelivery,
            TenantId = TenantSeed.Tenant1Id,
            Name = "Delivery Delay",
            Color = "#DC3545", // Red
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ConversationTag
        {
            Id = T1TagOrder,
            TenantId = TenantSeed.Tenant1Id,
            Name = "Order Placement",
            Color = "#28A745", // Green
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },

        // Tenant 2
        new ConversationTag
        {
            Id = T2TagPrice,
            TenantId = TenantSeed.Tenant2Id,
            Name = "Price Inquiry",
            Color = "#17A2B8", // Teal
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ConversationTag
        {
            Id = T2TagProduct,
            TenantId = TenantSeed.Tenant2Id,
            Name = "Product Info",
            Color = "#6F42C1", // Purple
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ConversationTag
        {
            Id = T2TagOrder,
            TenantId = TenantSeed.Tenant2Id,
            Name = "Order Placement",
            Color = "#28A745", // Green
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }
    };
}
