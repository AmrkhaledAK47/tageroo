# M-21 Postman Examples

Use the existing authenticated collection variables for `baseUrl`, bearer token, conversation, and products.

## Mixed message

```http
POST {{baseUrl}}/api/conversations/{{conversationId}}/messages
Authorization: Bearer {{accessToken}}
Content-Type: application/json

{
  "clientMessageId": "replace-with-one-stable-guid",
  "content": "These are the available options.",
  "productIds": ["{{productId}}", "{{secondProductId}}"]
}
```

Reuse the same client ID for every retry of this logical send.

## Product-only message

```json
{
  "clientMessageId": "replace-with-one-stable-guid",
  "content": null,
  "productIds": ["{{productId}}"]
}
```

## Picker

```http
GET {{baseUrl}}/api/products?status=active&search=jacket&page=1&pageSize=25
Authorization: Bearer {{accessToken}}
```

## Public product

```http
GET {{baseUrl}}/api/public/stores/{{tenantSlug}}/products/{{productId}}
```

Expected assertions:

- The HTTP result uses the standard `GeneralResult` envelope.
- `data.message.productAttachments` preserves request order.
- Mixed messages contain `text` and `product_carousel` delivery parts.
- Repeating the same client ID creates no additional message or dispatch.
- Invalid, inactive, foreign, or image-less products return stable catalog error codes without provider details.
