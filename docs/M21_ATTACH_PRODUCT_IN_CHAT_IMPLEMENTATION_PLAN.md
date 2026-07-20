# M-21 Attach Product in Chat: Implementation and Delivery Record

## Story

| Field | Value |
|---|---|
| ID | M-21 |
| Epic | E5 - Product & Catalog Management |
| Priority | High |
| Story points | 3 |
| Sprint | 3 |
| Phase | 1 (Manual) |
| Dependencies | M-03, M-14, SYS-03 |

As a merchant, I want to attach products from my catalog directly into chat conversations so customers can see what I am offering.

## Architecture Decision

One TagerAI `Message` is the logical unit used for idempotency, history, optimistic reconciliation, and aggregate delivery status. A logical message may contain optional text and one to ten immutable product snapshots. Instagram receives text and the product carousel as separate provider deliveries because a Generic Template carousel cannot also carry a normal text bubble.

Each provider delivery is represented by a `MessageDispatch`. Text is dispatched first and the carousel second. Each dispatch owns its provider message ID, status, attempt count, and sanitized error. A successful part is never sent again when a failed part is retried.

The existing conversation remains the routing authority. Every send, retry, receipt, and `mark_seen` operation resolves the exact `Conversation.ChannelId`; no code may select the first connected channel.

Product cards are immutable snapshots. Later catalog edits or soft deletion do not alter historical chat messages. Generic media `Attachment` remains unchanged.

## Public Contracts

### Send message

```http
POST /api/conversations/{conversationId}/messages
Content-Type: application/json

{
  "clientMessageId": "9526553d-7559-4ac4-a40a-e295446721bf",
  "content": "These are the available options.",
  "productIds": [
    "1c17f978-020b-4f68-a9a2-c41f2729d361",
    "f7b32108-0791-444e-b9e8-ae6c55f9926c"
  ]
}
```

`content` and `productIds` are optional individually; at least one must be supplied. Product IDs must be distinct. One through ten active, tenant-owned, shareable products are accepted. Text-only requests remain backward compatible.

The response and existing `ReceiveMessage` event contain the complete logical message, including:

```ts
interface MessageProductAttachment {
  id: Guid;
  productId: Guid;
  productName: string;
  price: number;
  currencyCode: "EGP";
  imageUrl: string;
  productUrl: string;
  sortOrder: number;
  createdAt: IsoDateTime;
}

interface MessageDeliveryPart {
  id: Guid;
  kind: "text" | "product_carousel";
  providerMessageId: string | null;
  deliveryStatus: DeliveryStatus;
  attemptCount: number;
  errorMessage: string | null;
  createdAt: IsoDateTime;
  updatedAt: IsoDateTime;
}
```

### Product picker

```http
GET /api/products?status=active&search=jacket&page=1&pageSize=25
```

Each picker row includes `isShareable` and `shareErrorCode`. Products without a valid public HTTPS image remain visible but cannot be selected.

### Public storefront product

```http
GET /api/public/stores/{tenantSlug}/products/{productId}
```

This endpoint is anonymous and exposes active storefront display data only. Missing, inactive, deleted, image-less, and invalid-tenant resources return the same safe `404` result.

Generated links use `{Storefront:BaseUrl}/store/{tenantSlug}/products/{productId}`.

## A-to-Z Delivery Stages

| Stage | Delivery | Status |
|---|---|---|
| A | Record logical-message, snapshot, dispatch, and exact-channel decisions | Complete |
| B | Move BLL tests and xUnit packages into `TagerAI.BLL.Tests` | Complete |
| C | Add provider-neutral `product`, `mixed`, `text`, and `product_carousel` vocabulary | Complete |
| D | Add validated `StorefrontSettings` and Aspire environment wiring | Complete |
| E | Add immutable `MessageProductAttachment` snapshots | Complete |
| F | Add per-part `MessageDispatch` persistence | Complete |
| G | Add tenant/message/order/provider lookup indexes and FK behavior | Complete |
| H | Generate and inspect one additive migration | Complete |
| I | Load requested products and first active variant images in one repository query | Complete |
| J | Enforce tenant, status, deletion, duplication, count, and HTTPS-image rules | Complete |
| K | Build ordered snapshots and storefront URLs before provider delivery | Complete |
| L | Add safe anonymous public product read | Complete |
| M | Validate idempotency ID, optional text, product count, distinctness, and content presence | Complete |
| N | Replace text-only provider input with provider-neutral outbound payloads | Complete |
| O | Serialize Instagram Generic Template carousels | Complete |
| P | Persist message, snapshots, and dispatches before external calls | Complete |
| Q | Dispatch text then carousel and persist each outcome independently | Complete |
| R | Aggregate logical status from all delivery parts | Complete |
| S | Retry failed parts only and preserve `clientMessageId` idempotency | Complete |
| T | Resolve receipts by dispatch provider ID, with legacy message-ID fallback | Complete |
| U | Include snapshots and parts in history, HTTP responses, and SignalR | Complete |
| V | Preview typed text or first product plus additional count | Complete |
| W | Require agent-or-owner permission and sanitize provider failures | Complete |
| X | Update contracts, schema, API, Postman, deployment, and master plan docs | Complete |
| Y | Run unit, payload, PostgreSQL integration, migration, and OpenAPI contract verification | Complete |
| Z | Deploy migration/config/backend, validate Meta sandbox, then build Angular UI | Pending deployment |

## Persistence

`message_product_attachments` stores ordered snapshots and uses `ON DELETE CASCADE` for the message and `ON DELETE RESTRICT` for the source product. `message_dispatches` stores one row per logical delivery kind. Provider message IDs are indexed but not globally unique because providers may reuse identifiers across connected accounts; isolation is enforced through dispatch -> message -> conversation -> channel.

The migration is additive and creates no destructive operations.

## Delivery and Retry Rules

- Product-only sends create one carousel dispatch.
- Mixed sends create text and carousel dispatches under one message.
- Any permanently failed part makes the aggregate message `failed`.
- Otherwise, the aggregate is the least-advanced part across pending, sent, delivered, and read.
- Retry sends only failed dispatches. Successful parts and snapshots are unchanged.
- Reusing `clientMessageId` returns the existing logical message and creates no new dispatches.
- Provider response payloads, tokens, and internal exceptions are never returned or logged.

## Stable Errors

| Code | Meaning |
|---|---|
| `Catalog.ProductMessage.NotShareable` | A selected product is foreign, missing, deleted, draft, or inactive |
| `Catalog.ProductMessage.ImageRequired` | A selected product has no valid public HTTPS image |
| `Catalog.PublicProduct.NotFound` | Public product cannot be exposed |

Request-shape failures use the standard FluentValidation `GeneralResult` response.

## Validation Matrix

- Text-only, product-only, and mixed sends; one through ten ordered products.
- Cross-tenant, inactive, deleted, duplicate, missing-image, and over-limit rejection.
- Snapshot remains unchanged after catalog edit or soft deletion.
- Mixed partial failure retries only the failed part.
- Repeated client ID creates one logical message and no extra dispatch rows.
- Carousel JSON, HTTPS links, EGP price, exact channel, provider IDs, and aggregate status.
- Public endpoint exposes active display data only.
- REST history and SignalR carry identical snapshots and delivery parts.

## Frontend Handoff

The Angular follow-up owns picker search, multi-selection, optimistic product cards, per-part failure feedback, retry, and responsive/accessibility validation. It must treat returned product snapshots as authoritative and must not re-fetch catalog data to render historical cards.

Required browser matrix: English/Arabic, light/dark, and 390/768/1024/1440px. The final Meta smoke test must confirm carousel rendering, public links, exact connected-account routing, delivery/read transitions, and persisted history.

## Rollout

1. Configure `Storefront__BaseUrl`, `Storefront__CurrencyCode=EGP`, and `Storefront__ProductButtonTitle`.
2. Apply the additive database migration.
3. Deploy the backend and confirm OpenAPI/Postman contracts.
4. Validate one- and multi-product carousels in the Meta sandbox.
5. Deploy the Angular picker and rich message cards.
6. Monitor sanitized dispatch failures and provider trace IDs.

## Out of Scope

Variant selection, inventory reservation, checkout, message edit/delete, non-Instagram sending, and unvalidated JSON product metadata are deferred. The dependency flow remains API -> BLL service/orchestrator -> DAL repository; no Manager layer is introduced.
