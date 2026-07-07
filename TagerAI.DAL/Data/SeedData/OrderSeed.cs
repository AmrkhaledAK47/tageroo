using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class OrderSeed
{
    public static readonly Order[] Data =
    [
        Order("a-order-1", "tenant-a", "a-cust-1", "a-conv-1", "ORD-2026-001", OrderStates.Received, 1450, OrderSourceTypes.AiExtracted, true, "a-agent-1", true, SeedIds.UpdatedAt.AddHours(-5), null),
        Order("a-order-2", "tenant-a", "a-cust-2", "a-conv-2", "ORD-2026-002", OrderStates.Confirmed, 2900, OrderSourceTypes.CustomerInitiated, false, "a-agent-1", true, SeedIds.UpdatedAt.AddDays(-1), null),
        Order("a-order-3", "tenant-a", "a-cust-4", null, "ORD-2026-003", OrderStates.Preparing, 1850, OrderSourceTypes.Manual, false, "a-owner", false, null, SeedIds.UpdatedAt.AddHours(-2)),
        Order("a-order-4", "tenant-a", "a-cust-1", "a-conv-4", "ORD-2026-004", OrderStates.Ready, 660, OrderSourceTypes.CustomerInitiated, false, "a-owner", true, SeedIds.UpdatedAt.AddDays(-3), null),
        Order("a-order-5", "tenant-a", "a-cust-4", "a-conv-4", "ORD-2026-005", OrderStates.Shipped, 1850, OrderSourceTypes.Manual, false, "a-agent-1", false, null, SeedIds.UpdatedAt.AddDays(-1)),
        Order("a-order-6", "tenant-a", "a-cust-2", null, "ORD-2026-006", OrderStates.Cancelled, 700, OrderSourceTypes.Manual, false, null, false, null, null),
        Order("b-order-1", "tenant-b", "b-cust-1", "b-conv-1", "ORD-2026-001", OrderStates.Received, 1250, OrderSourceTypes.CustomerInitiated, false, "b-agent", false, null, null),
        Order("b-order-2", "tenant-b", "b-cust-2", "b-conv-2", "ORD-2026-002", OrderStates.Shipped, 1040, OrderSourceTypes.Manual, false, "b-agent", true, SeedIds.UpdatedAt.AddDays(-2), SeedIds.UpdatedAt.AddDays(-1)),
        Order("b-order-3", "tenant-b", "b-cust-1", null, "ORD-2026-003", OrderStates.Cancelled, 1290, OrderSourceTypes.Manual, false, null, false, null, null)
    ];

    public static readonly OrderItem[] OrderItemsData =
    [
        Item("oi-a-1", "tenant-a", "a-order-1", "stk-a-black-m", "Black Satin Dress", "Black", "M", 1450, 1),
        Item("oi-a-2", "tenant-a", "a-order-2", "stk-a-black-s", "Black Satin Dress", "Black", "S", 1450, 2),
        Item("oi-a-3", "tenant-a", "a-order-3", "stk-a-abaya-m", "Embroidered Abaya", "Navy", "M", 1850, 1),
        Item("oi-a-4", "tenant-a", "a-order-4", "stk-a-scarf-one", "Chiffon Scarf", "Beige", "One Size", 220, 3),
        Item("oi-a-5", "tenant-a", "a-order-5", "stk-a-abaya-l", "Embroidered Abaya", "Navy", "L", 1850, 1),
        Item("oi-a-6", "tenant-a", "a-order-6", null, "Custom Phone Order", null, null, 700, 1),
        Item("oi-b-1", "tenant-b", "b-order-1", "stk-b-hoodie-l", "Oversized Cairo Hoodie", "Grey", "L", 1250, 1),
        Item("oi-b-2", "tenant-b", "b-order-2", "stk-b-tee-m", "Downtown Graphic Tee", "White", "M", 520, 2),
        Item("oi-b-3", "tenant-b", "b-order-3", "stk-b-hoodie-black-m", "Oversized Cairo Hoodie", "Black", "M", 1290, 1)
    ];

    public static readonly OrderStatusHistory[] StatusHistoryData =
    [
        Hist("h-a1-1", "tenant-a", "a-order-1", null, OrderStates.Received, null, true, null, 1),
        Hist("h-a2-1", "tenant-a", "a-order-2", null, OrderStates.Received, "a-agent-1", false, null, 1),
        Hist("h-a2-2", "tenant-a", "a-order-2", OrderStates.Received, OrderStates.Confirmed, "a-agent-1", false, null, 2),
        Hist("h-a3-1", "tenant-a", "a-order-3", null, OrderStates.Received, "a-owner", false, null, 1),
        Hist("h-a3-2", "tenant-a", "a-order-3", OrderStates.Received, OrderStates.Confirmed, "a-owner", false, null, 2),
        Hist("h-a3-3", "tenant-a", "a-order-3", OrderStates.Confirmed, OrderStates.Preparing, "a-owner", false, null, 3),
        Hist("h-a4-1", "tenant-a", "a-order-4", null, OrderStates.Received, "a-owner", false, null, 1),
        Hist("h-a4-2", "tenant-a", "a-order-4", OrderStates.Received, OrderStates.Confirmed, "a-owner", false, null, 2),
        Hist("h-a4-3", "tenant-a", "a-order-4", OrderStates.Confirmed, OrderStates.Preparing, "a-owner", false, null, 3),
        Hist("h-a4-4", "tenant-a", "a-order-4", OrderStates.Preparing, OrderStates.Ready, "a-owner", false, null, 4),
        Hist("h-a5-1", "tenant-a", "a-order-5", null, OrderStates.Received, "a-agent-1", false, null, 1),
        Hist("h-a5-2", "tenant-a", "a-order-5", OrderStates.Received, OrderStates.Confirmed, "a-agent-1", false, null, 2),
        Hist("h-a5-3", "tenant-a", "a-order-5", OrderStates.Confirmed, OrderStates.Preparing, "a-agent-1", false, null, 3),
        Hist("h-a5-4", "tenant-a", "a-order-5", OrderStates.Preparing, OrderStates.Ready, "a-agent-1", false, null, 4),
        Hist("h-a5-5", "tenant-a", "a-order-5", OrderStates.Ready, OrderStates.Shipped, "a-agent-1", false, null, 5),
        Hist("h-a6-1", "tenant-a", "a-order-6", null, OrderStates.Received, null, false, null, 1),
        Hist("h-a6-2", "tenant-a", "a-order-6", OrderStates.Received, OrderStates.Cancelled, null, false, "العميل غيّر رأيه", 2),
        Hist("h-b1-1", "tenant-b", "b-order-1", null, OrderStates.Received, "b-agent", false, null, 1),
        Hist("h-b2-1", "tenant-b", "b-order-2", null, OrderStates.Received, "b-agent", false, null, 1),
        Hist("h-b2-2", "tenant-b", "b-order-2", OrderStates.Received, OrderStates.Confirmed, "b-agent", false, null, 2),
        Hist("h-b2-3", "tenant-b", "b-order-2", OrderStates.Confirmed, OrderStates.Preparing, "b-agent", false, null, 3),
        Hist("h-b2-4", "tenant-b", "b-order-2", OrderStates.Preparing, OrderStates.Ready, "b-agent", false, null, 4),
        Hist("h-b2-5", "tenant-b", "b-order-2", OrderStates.Ready, OrderStates.Shipped, "b-agent", false, null, 5),
        Hist("h-b3-1", "tenant-b", "b-order-3", null, OrderStates.Received, null, false, null, 1),
        Hist("h-b3-2", "tenant-b", "b-order-3", OrderStates.Received, OrderStates.Cancelled, null, false, "Customer changed size twice.", 2)
    ];

    private static Order Order(string id, string tenant, string customer, string? conversation, string number, string state, decimal total, string source, bool ai, string? assignedTo, bool sent, DateTimeOffset? sentAt, DateTimeOffset? exportedAt) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        CustomerId = SeedIds.Id(customer),
        ConversationId = conversation is null ? null : SeedIds.Id(conversation),
        OrderNumber = number,
        CurrentState = state,
        TotalAmount = total,
        Phone = tenant == "tenant-a" ? "+20 100 555 1122" : "+20 111 222 3399",
        ShippingAddress = tenant == "tenant-a" ? "Nasr City, Cairo" : "Maadi, Cairo",
        City = "Cairo",
        SpecialInstructions = source == OrderSourceTypes.Manual ? null : "Call before delivery.",
        SourceType = source,
        ConfirmedByAi = ai,
        AssignedTo = assignedTo is null ? null : SeedIds.Id(assignedTo),
        ConfirmationSent = sent,
        ConfirmationSentAt = sentAt,
        ExportedAt = exportedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt,
        CreatedBy = SeedIds.Id("platform-admin"),
        UpdatedBy = SeedIds.Id("platform-admin")
    };

    private static OrderItem Item(string id, string tenant, string order, string? stock, string product, string? variant, string? size, decimal unitPrice, int quantity) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        OrderId = SeedIds.Id(order),
        ProductVariantSizeStockId = stock is null ? null : SeedIds.Id(stock),
        ProductName = product,
        VariantLabel = variant,
        SizeLabel = size,
        UnitPrice = unitPrice,
        Quantity = quantity,
        Subtotal = unitPrice * quantity,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt
    };

    private static OrderStatusHistory Hist(string id, string tenant, string order, string? from, string to, string? changedBy, bool byAi, string? note, int offsetHours) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        OrderId = SeedIds.Id(order),
        FromStatus = from,
        ToStatus = to,
        ChangedBy = changedBy is null ? null : SeedIds.Id(changedBy),
        ChangedByAi = byAi,
        Note = note,
        CreatedAt = SeedIds.CreatedAt.AddHours(offsetHours)
    };
}
