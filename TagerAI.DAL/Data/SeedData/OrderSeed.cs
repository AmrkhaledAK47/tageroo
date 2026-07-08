using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class OrderSeed
{
    public static readonly List<Order> Data;
    public static readonly List<OrderItem> OrderItemsData;
    public static readonly List<OrderStatusHistory> StatusHistoryData;

    static OrderSeed()
    {
        Data = new List<Order>();
        OrderItemsData = new List<OrderItem>();
        StatusHistoryData = new List<OrderStatusHistory>();

        var fixedDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var states = new[]
        {
            OrderStates.Received,
            OrderStates.Confirmed,
            OrderStates.Preparing,
            OrderStates.Ready,
            OrderStates.Shipped,
            OrderStates.Delivered,
            OrderStates.Complete,
            OrderStates.Cancelled
        };

        var fashionColors = new[] { "Black", "White", "Navy Blue", "Heather Grey", "Olive Green" };
        var fashionSizes = new[] { "XS", "S", "M", "L", "XL" };

        var t1Variants = ProductVariantSeed.Data.FindAll(v => v.TenantId == TenantSeed.Tenant1Id);
        var t2Variants = ProductVariantSeed.Data.FindAll(v => v.TenantId == TenantSeed.Tenant2Id);

        // ==========================================
        // TENANT 1: URBAN WEAR ORDERS (40 orders)
        // ==========================================
        for (int i = 0; i < 40; i++)
        {
            var customer = CustomerSeed.Data[i % 25];
            var orderId = DeterministicGuid.Create($"t1-order-{i}");
            var orderState = states[i % states.Length];
            var orderNumber = $"ORD-UW-{1000 + i}";

            var assignedAgent = i % 2 == 0 ? UserSeed.T1Agent1Id : UserSeed.T1Agent2Id;
            var shippingCt = customer.City ?? "Amman";
            var shippingAd = customer.Address ?? "Amman, Jordan";

            // Determine items
            int itemQty = (i % 3) + 2; // 2, 3, or 4 items
            var selectedItems = new List<OrderItem>();
            decimal totalAmount = 0m;

            for (int itemIdx = 0; itemIdx < itemQty; itemIdx++)
            {
                var variant = t1Variants[(i + itemIdx) % t1Variants.Count];
                var size = fashionSizes[(i + itemIdx) % fashionSizes.Length];

                // Retrieve size stock
                var stockId = DeterministicGuid.Create($"stock-{variant.Id}-{size}");
                var product = ProductSeed.Data.Find(p => p.Id == variant.ProductId);

                var qty = 1 + (itemIdx % 2); // 1 or 2
                var itemSubtotal = variant.Price * qty;
                totalAmount += itemSubtotal;

                selectedItems.Add(new OrderItem
                {
                    Id = DeterministicGuid.Create($"t1-order-item-{i}-{itemIdx}"),
                    TenantId = TenantSeed.Tenant1Id,
                    OrderId = orderId,
                    ProductVariantSizeStockId = stockId,
                    ProductName = product?.Name ?? "Fashion Product",
                    VariantLabel = variant.Color,
                    SizeLabel = size,
                    UnitPrice = variant.Price,
                    Quantity = qty,
                    Subtotal = itemSubtotal,
                    CreatedAt = fixedDate.AddHours(i),
                    UpdatedAt = fixedDate.AddHours(i)
                });
            }

            OrderItemsData.AddRange(selectedItems);

            var conversationId = DeterministicGuid.Create($"conv-{customer.Id}");

            var newOrder = new Order
            {
                Id = orderId,
                TenantId = TenantSeed.Tenant1Id,
                CustomerId = customer.Id,
                ConversationId = conversationId,
                OrderNumber = orderNumber,
                CurrentState = orderState,
                TotalAmount = totalAmount,
                Phone = customer.Phone ?? "+962790000000",
                ShippingAddress = shippingAd,
                City = shippingCt,
                SpecialInstructions = i % 5 == 0 ? "Call before delivery please." : null,
                SourceType = i % 2 == 0 ? OrderSourceTypes.Manual : OrderSourceTypes.AiExtracted,
                ConfirmedByAi = i % 2 != 0,
                AssignedTo = assignedAgent,
                ConfirmationSent = orderState != OrderStates.Received,
                ConfirmationSentAt = orderState != OrderStates.Received ? fixedDate.AddMinutes(i * 10) : null,
                CreatedAt = fixedDate.AddHours(i),
                UpdatedAt = fixedDate.AddHours(i)
            };

            Data.Add(newOrder);

            // Generate status history for this order
            GenerateHistory(orderId, TenantSeed.Tenant1Id, orderState, assignedAgent, fixedDate.AddHours(i));
        }

        // ==========================================
        // TENANT 2: ELEGANCE ACCESSORIES ORDERS (40 orders)
        // ==========================================
        for (int i = 0; i < 40; i++)
        {
            var customer = CustomerSeed.Data[25 + (i % 25)];
            var orderId = DeterministicGuid.Create($"t2-order-{i}");
            var orderState = states[i % states.Length];
            var orderNumber = $"ORD-EA-{1000 + i}";

            var assignedAgent = i % 2 == 0 ? UserSeed.T2Agent1Id : UserSeed.T2Agent2Id;
            var shippingCt = customer.City ?? "Amman";
            var shippingAd = customer.Address ?? "Amman, Jordan";

            // Determine items
            int itemQty = (i % 3) + 2; // 2, 3, or 4 items
            var selectedItems = new List<OrderItem>();
            decimal totalAmount = 0m;

            for (int itemIdx = 0; itemIdx < itemQty; itemIdx++)
            {
                var variant = t2Variants[(i + itemIdx) % t2Variants.Count];
                var stockId = DeterministicGuid.Create($"stock-{variant.Id}-Default");
                var product = ProductSeed.Data.Find(p => p.Id == variant.ProductId);

                var qty = 1 + (itemIdx % 2); // 1 or 2
                var itemSubtotal = variant.Price * qty;
                totalAmount += itemSubtotal;

                selectedItems.Add(new OrderItem
                {
                    Id = DeterministicGuid.Create($"t2-order-item-{i}-{itemIdx}"),
                    TenantId = TenantSeed.Tenant2Id,
                    OrderId = orderId,
                    ProductVariantSizeStockId = stockId,
                    ProductName = product?.Name ?? "Accessory Product",
                    VariantLabel = variant.Color,
                    SizeLabel = "Default",
                    UnitPrice = variant.Price,
                    Quantity = qty,
                    Subtotal = itemSubtotal,
                    CreatedAt = fixedDate.AddHours(i),
                    UpdatedAt = fixedDate.AddHours(i)
                });
            }

            OrderItemsData.AddRange(selectedItems);

            var conversationId = DeterministicGuid.Create($"conv-{customer.Id}");

            var newOrder = new Order
            {
                Id = orderId,
                TenantId = TenantSeed.Tenant2Id,
                CustomerId = customer.Id,
                ConversationId = conversationId,
                OrderNumber = orderNumber,
                CurrentState = orderState,
                TotalAmount = totalAmount,
                Phone = customer.Phone ?? "+962780000000",
                ShippingAddress = shippingAd,
                City = shippingCt,
                SpecialInstructions = i % 4 == 0 ? "Gift warp requested." : null,
                SourceType = i % 2 == 0 ? OrderSourceTypes.Manual : OrderSourceTypes.CustomerInitiated,
                ConfirmedByAi = false,
                AssignedTo = assignedAgent,
                ConfirmationSent = orderState != OrderStates.Received,
                ConfirmationSentAt = orderState != OrderStates.Received ? fixedDate.AddMinutes(i * 10) : null,
                CreatedAt = fixedDate.AddHours(i),
                UpdatedAt = fixedDate.AddHours(i)
            };

            Data.Add(newOrder);

            // Generate status history for this order
            GenerateHistory(orderId, TenantSeed.Tenant2Id, orderState, assignedAgent, fixedDate.AddHours(i));
        }
    }

    private static void GenerateHistory(Guid orderId, Guid tenantId, string targetState, Guid agentId, DateTimeOffset baseTime)
    {
        var transitions = new List<(string? From, string To, string Note)>();

        if (targetState == OrderStates.Received)
        {
            transitions.Add((null, OrderStates.Received, "Order received in system."));
        }
        else if (targetState == OrderStates.Confirmed)
        {
            transitions.Add((null, OrderStates.Received, "Order received in system."));
            transitions.Add((OrderStates.Received, OrderStates.Confirmed, "Order confirmed by agent."));
        }
        else if (targetState == OrderStates.Preparing)
        {
            transitions.Add((null, OrderStates.Received, "Order received."));
            transitions.Add((OrderStates.Received, OrderStates.Confirmed, "Order verified and confirmed."));
            transitions.Add((OrderStates.Confirmed, OrderStates.Preparing, "Order sent to warehouse for preparation."));
        }
        else if (targetState == OrderStates.Ready)
        {
            transitions.Add((null, OrderStates.Received, "Order received."));
            transitions.Add((OrderStates.Received, OrderStates.Confirmed, "Order confirmed."));
            transitions.Add((OrderStates.Confirmed, OrderStates.Preparing, "Preparing items."));
            transitions.Add((OrderStates.Preparing, OrderStates.Ready, "Order packed and ready for carrier."));
        }
        else if (targetState == OrderStates.Shipped)
        {
            transitions.Add((null, OrderStates.Received, "Order received."));
            transitions.Add((OrderStates.Received, OrderStates.Confirmed, "Order confirmed."));
            transitions.Add((OrderStates.Confirmed, OrderStates.Preparing, "Preparing items."));
            transitions.Add((OrderStates.Preparing, OrderStates.Ready, "Order is fully packed."));
            transitions.Add((OrderStates.Ready, OrderStates.Shipped, "Handed over to courier. Tracking number generated."));
        }
        else if (targetState == OrderStates.Delivered)
        {
            transitions.Add((null, OrderStates.Received, "Order received."));
            transitions.Add((OrderStates.Received, OrderStates.Confirmed, "Order confirmed."));
            transitions.Add((OrderStates.Confirmed, OrderStates.Preparing, "Preparing items."));
            transitions.Add((OrderStates.Preparing, OrderStates.Ready, "Order is fully packed."));
            transitions.Add((OrderStates.Ready, OrderStates.Shipped, "Handed over to courier."));
            transitions.Add((OrderStates.Shipped, OrderStates.Delivered, "Package delivered to customer."));
        }
        else if (targetState == OrderStates.Complete)
        {
            transitions.Add((null, OrderStates.Received, "Order received."));
            transitions.Add((OrderStates.Received, OrderStates.Confirmed, "Order confirmed."));
            transitions.Add((OrderStates.Confirmed, OrderStates.Preparing, "Preparing items."));
            transitions.Add((OrderStates.Preparing, OrderStates.Ready, "Order is fully packed."));
            transitions.Add((OrderStates.Ready, OrderStates.Shipped, "Handed over to courier."));
            transitions.Add((OrderStates.Shipped, OrderStates.Delivered, "Package delivered to customer."));
            transitions.Add((OrderStates.Delivered, OrderStates.Complete, "Order finalized and completed."));
        }
        else if (targetState == OrderStates.Cancelled)
        {
            transitions.Add((null, OrderStates.Received, "Order received."));
            transitions.Add((OrderStates.Received, OrderStates.Cancelled, "Order cancelled as requested by customer."));
        }

        for (int step = 0; step < transitions.Count; step++)
        {
            var t = transitions[step];
            StatusHistoryData.Add(new OrderStatusHistory
            {
                Id = DeterministicGuid.Create($"history-{orderId}-{step}"),
                TenantId = tenantId,
                OrderId = orderId,
                FromStatus = t.From,
                ToStatus = t.To,
                ChangedBy = agentId,
                ChangedByAi = false,
                Note = t.Note,
                CreatedAt = baseTime.AddMinutes(step * 15)
            });
        }
    }
}
