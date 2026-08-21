using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TagerAI.AI.Models.Responses;

public class GuidNullableConverter : JsonConverter<Guid?>
{
    public override Guid? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var value = reader.GetString();
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            if (Guid.TryParse(value, out var guid))
            {
                return guid;
            }
        }

        throw new JsonException($"Cannot convert token {reader.TokenType} to Guid?");
    }

    public override void Write(Utf8JsonWriter writer, Guid? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            writer.WriteStringValue(value.Value.ToString());
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}

public class ExtractedOrderItem
{
    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;

    [JsonPropertyName("color")]
    public string? Color { get; set; }

    [JsonPropertyName("size")]
    public string? Size { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonPropertyName("productId")]
    [JsonConverter(typeof(GuidNullableConverter))]
    public Guid? ProductId { get; set; }

    [JsonPropertyName("productVariantId")]
    [JsonConverter(typeof(GuidNullableConverter))]
    public Guid? ProductVariantId { get; set; }

    [JsonPropertyName("sizeStockId")]
    [JsonConverter(typeof(GuidNullableConverter))]
    public Guid? SizeStockId { get; set; }
}
