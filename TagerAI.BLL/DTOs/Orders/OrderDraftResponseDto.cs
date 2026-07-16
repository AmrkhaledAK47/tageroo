using System;
using System.Collections.Generic;

namespace TagerAI.BLL.DTOs.Orders;

public class OrderDraftResponseDto
{
    public Guid ConversationId { get; set; }
    public Guid CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerAvatar { get; set; }
    public string? CustomerPhone { get; set; }
    public string? CustomerCity { get; set; }

    public decimal CartTotal { get; set; }
    public bool IsValid { get; set; }
    
    public List<OrderDraftItemResponseDto> Lines { get; set; } = new();
}

public class OrderDraftItemResponseDto
{
    public Guid ProductId { get; set; }
    public Guid ProductVariantId { get; set; }
    public Guid SizeStockId { get; set; }
    public int Quantity { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public string VariantName { get; set; } = string.Empty;
    public string SizeName { get; set; } = string.Empty;
    
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }

    public bool IsValid { get; set; }
    public List<string> ValidationReasons { get; set; } = new();
}
