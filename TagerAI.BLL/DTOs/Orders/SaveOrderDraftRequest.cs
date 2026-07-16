using System;

namespace TagerAI.BLL.DTOs.Orders;

public class SaveOrderDraftRequest
{
    public SaveOrderDraftItemDto[] Items { get; set; } = Array.Empty<SaveOrderDraftItemDto>();
}

public class SaveOrderDraftItemDto
{
    public Guid ProductId { get; set; }
    public Guid ProductVariantId { get; set; }
    public Guid SizeStockId { get; set; }
    public int Quantity { get; set; }
}
