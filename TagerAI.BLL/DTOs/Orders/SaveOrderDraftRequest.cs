using System;
using System.Text.Json.Serialization;

namespace TagerAI.BLL.DTOs.Orders;

public class SaveOrderDraftRequest
{
    public SaveOrderDraftItemDto[] Items { get; set; } = Array.Empty<SaveOrderDraftItemDto>();
}

public class SaveOrderDraftItemDto
{
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }

    [JsonPropertyName("productVariantId")]
    public Guid ProductVariantId { get; set; }

    [JsonPropertyName("sizeStockId")]
    public Guid SizeStockId { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
}
