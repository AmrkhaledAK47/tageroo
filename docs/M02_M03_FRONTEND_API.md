# M-02 and M-03 Frontend API Contract

This document is the implementation contract for the Angular Inbox (M-02) and Chat (M-03). It describes the backend as it exists now, including REST payloads, SignalR events, pagination, idempotency, and frontend state reconciliation.

## 1. Runtime and Authentication

Use the Aspire-discovered API origin. Local examples in this document use:

```text
https://localhost:7037
```

REST routes start with `/api`. The SignalR hub does not:

```text
REST:    https://localhost:7037/api
SignalR: https://localhost:7037/hubs/inbox
```

Every Inbox and Chat request requires:

```http
Authorization: Bearer <access-token>
Content-Type: application/json
```

The JWT must contain `tenant_id`. Tenant isolation is derived from that claim; the frontend must never send a tenant ID in inbox request bodies or query parameters.

After switching tenants:

1. Stop the existing SignalR connection.
2. Replace the access and refresh tokens with the tokens returned by tenant switch.
3. Clear all inbox/chat state from the previous tenant.
4. Reconnect SignalR with the new access token.
5. Reload conversations, unread count, and the selected conversation.

## 2. Common TypeScript Contracts

ASP.NET Core serializes DTO properties as camelCase. GUIDs and date-time values are JSON strings.

```ts
export type Guid = string;
export type IsoDateTime = string;

export interface ApiError {
  type: 'Validation' | 'Unauthorized' | 'NotFound' | 'Conflict' | 'Failure';
  code: string;
  message: string;
}

export interface GeneralResult<T> {
  success: boolean;
  data: T | null;
  errors: ApiError[];
}

export interface PaginatedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface CursorPage<T> {
  items: T[];
  nextCursor: string | null;
  hasMore: boolean;
}
```

### Domain values

```ts
export type ConversationStatus = 'open' | 'resolved' | 'snoozed';
export type SenderType = 'customer' | 'agent' | 'ai';
export type ContentType =
  | 'text'
  | 'image'
  | 'video'
  | 'audio'
  | 'document'
  | 'sticker';
export type DeliveryStatus =
  | 'pending'
  | 'sent'
  | 'delivered'
  | 'read'
  | 'failed';
export type ChannelStatus =
  | 'connected'
  | 'disconnected'
  | 'error'
  | 'expired';
```

Treat unknown string values defensively. These are database string values and may be extended later.

### Inbox and message DTOs

```ts
export interface ConversationSummary {
  id: Guid;
  customerId: Guid;
  customerName: string | null;
  customerHandle: string | null;
  channelId: Guid;
  channelType: string;
  channelDisplayName: string;
  channelExternalAccountId: string;
  channelStatus: ChannelStatus;
  lastMessagePreview: string | null;
  lastMessageAt: IsoDateTime | null;
  unreadCount: number;
  status: ConversationStatus;
  assignedTo: Guid | null;
}

export interface ConversationDetails {
  id: Guid;
  customerId: Guid;
  customerName: string | null;
  customerHandle: string | null;
  customerLastActiveAt: IsoDateTime | null;
  channelId: Guid;
  channelType: string;
  channelDisplayName: string;
  channelExternalAccountId: string;
  channelStatus: ChannelStatus;
  unreadCount: number;
  status: ConversationStatus;
  assignedTo: Guid | null;
  createdAt: IsoDateTime;
}

export interface Message {
  id: Guid;
  conversationId: Guid;
  clientMessageId: Guid | null;
  senderType: SenderType;
  senderId: Guid | null;
  content: string;
  contentType: ContentType;
  deliveryStatus: DeliveryStatus;
  aiGenerated: boolean;
  lastError: string | null;
  createdAt: IsoDateTime;
}

export interface UnreadCount {
  totalUnreadCount: number;
  channelId: Guid | null;
  channelUnreadCount: number;
}

export interface ConversationRead {
  conversationId: Guid;
  channelId: Guid;
  totalUnreadCount: number;
  channelUnreadCount: number;
}
```

For display, use `customerName`, then `customerHandle`, then a neutral fallback such as `Instagram customer`. Do not assume `customerHandle` is always a username; real webhook conversations store the Instagram-scoped customer identifier there.

## 3. M-02 Inbox Endpoints

### 3.1 List conversations

```http
GET /api/conversations?channelId={optionalChannelId}&pageNumber=1&pageSize=25
```

Rules:

- Defaults: `pageNumber=1`, `pageSize=25`.
- `pageNumber` values below 1 become 1.
- `pageSize` is clamped to 1 through 100.
- Omit `channelId` to return conversations from every channel in the active tenant.
- Supply `channelId` to return only that tenant-owned channel. A foreign or missing channel returns `404` with code `ChannelNotFound`.
- Results are ordered by `lastMessageAt DESC`, then conversation ID descending.
- This is numbered pagination, not cursor pagination.

Response: `GeneralResult<PaginatedList<ConversationSummary>>`

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "b3ca0451-7bc2-47bc-b602-118e1647bb2e",
        "customerId": "445184b5-5de7-4812-9e3d-f6069408e63c",
        "customerName": "Mariam",
        "customerHandle": "17890000123456789",
        "channelId": "8bc04bac-e271-40ec-a2b1-45645b3320a5",
        "channelType": "instagram",
        "channelDisplayName": "tagerai_cairo",
        "channelExternalAccountId": "17841400000000000",
        "channelStatus": "connected",
        "lastMessagePreview": "Is the blue jacket available?",
        "lastMessageAt": "2026-07-14T12:40:31.103Z",
        "unreadCount": 2,
        "status": "open",
        "assignedTo": null
      }
    ],
    "totalCount": 1,
    "pageNumber": 1,
    "pageSize": 25,
    "totalPages": 1,
    "hasPreviousPage": false,
    "hasNextPage": false
  },
  "errors": []
}
```

Because realtime events can reorder the list while later pages are loading, merge conversations by `id`; never concatenate pages without deduplication.

### 3.2 Get unread counts

```http
GET /api/conversations/unread-count?channelId={optionalChannelId}
```

Response: `GeneralResult<UnreadCount>`

```json
{
  "success": true,
  "data": {
    "totalUnreadCount": 7,
    "channelId": "8bc04bac-e271-40ec-a2b1-45645b3320a5",
    "channelUnreadCount": 3
  },
  "errors": []
}
```

`totalUnreadCount` is always tenant-wide. `channelUnreadCount` is scoped to the requested tenant-owned channel. When `channelId` is omitted, `channelId` is `null` and both counts are equal. A foreign or missing channel returns the safe `ChannelNotFound` response.

### 3.3 Get conversation header

```http
GET /api/conversations/{conversationId}
```

Response: `GeneralResult<ConversationDetails>`

```json
{
  "success": true,
  "data": {
    "id": "b3ca0451-7bc2-47bc-b602-118e1647bb2e",
    "customerId": "445184b5-5de7-4812-9e3d-f6069408e63c",
    "customerName": "Mariam",
    "customerHandle": "17890000123456789",
    "customerLastActiveAt": "2026-07-14T12:40:31.103Z",
    "channelId": "8bc04bac-e271-40ec-a2b1-45645b3320a5",
    "channelType": "instagram",
    "channelDisplayName": "tagerai_cairo",
    "channelExternalAccountId": "17841400000000000",
    "channelStatus": "connected",
    "unreadCount": 2,
    "status": "open",
    "assignedTo": null,
    "createdAt": "2026-07-13T09:10:00Z"
  },
  "errors": []
}
```

Missing or cross-tenant IDs return `404` with code `ConversationNotFound`.

### 3.4 Mark conversation read

```http
PUT /api/conversations/{conversationId}/read
```

There is no request body.

Response: `GeneralResult<ConversationRead>`

```json
{
  "success": true,
  "data": {
    "conversationId": "b3ca0451-7bc2-47bc-b602-118e1647bb2e",
    "channelId": "8bc04bac-e271-40ec-a2b1-45645b3320a5",
    "totalUnreadCount": 5,
    "channelUnreadCount": 2
  },
  "errors": []
}
```

On success:

- Local unread count is already zero and can be updated immediately in the UI.
- `totalUnreadCount` is authoritative for the tenant badge.
- `channelUnreadCount` is authoritative for the matching channel filter.
- Instagram `mark_seen` is queued durably and happens asynchronously.
- Instagram failure does not roll back the local read action.
- Repeated calls are safe; an active external `mark_seen` action is deduplicated.

The server also broadcasts `ConversationRead` to every active client in the tenant.

## 4. M-03 Chat Endpoints

### 4.1 Load message history

Initial page:

```http
GET /api/conversations/{conversationId}/messages?pageSize=50
```

Older page:

```http
GET /api/conversations/{conversationId}/messages?before={nextCursor}&pageSize=50
```

Response: `GeneralResult<CursorPage<Message>>`

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "fd2555cd-ed6a-455a-9781-8cc5f1db7255",
        "conversationId": "b3ca0451-7bc2-47bc-b602-118e1647bb2e",
        "clientMessageId": null,
        "senderType": "customer",
        "senderId": null,
        "content": "Is the blue jacket available?",
        "contentType": "text",
        "deliveryStatus": "delivered",
        "aiGenerated": false,
        "lastError": null,
        "createdAt": "2026-07-14T12:40:31.103Z"
      }
    ],
    "nextCursor": "NjM4ODgwNjAwMzExMDMwMDAwOmZkMjU1NW...",
    "hasMore": true
  },
  "errors": []
}
```

Pagination rules:

- Default `pageSize=50`; valid effective range is 1 through 100.
- Items in every response are ordered oldest-to-newest for direct chat display.
- `nextCursor` points to messages older than the first item in the current page.
- Treat the cursor as opaque. Do not parse, modify, or persist assumptions about it.
- URL-encode the cursor when adding it to the query string.
- When prepending older messages, preserve the scroll anchor so content does not jump.
- Stop requesting history when `hasMore=false` or `nextCursor=null`.
- Invalid cursors return `400` with code `InvalidCursor`.

### 4.2 Send text and product messages (M-21)

```http
POST /api/conversations/{conversationId}/messages
Content-Type: application/json

{
  "clientMessageId": "9526553d-7559-4ac4-a40a-e295446721bf",
  "content": "Yes, these are available.",
  "productIds": [
    "1c17f978-020b-4f68-a9a2-c41f2729d361",
    "f7b32108-0791-444e-b9e8-ae6c55f9926c"
  ]
}
```

Validation:

- `clientMessageId` is required and must be a non-empty GUID.
- `content` is optional and has a maximum length of 1000 characters.
- `productIds` is optional. When present, it contains 1-10 distinct product IDs.
- At least nonblank text or one product is required.
- Products must belong to the active tenant, be active/not deleted, and have a public HTTPS image.
- Text-only requests remain backward compatible.

Generate `clientMessageId` once in the browser with `crypto.randomUUID()`. Reuse that same value for every retry of the same logical message. Generate a new value only for a genuinely new message.

Response: `GeneralResult<SendMessageResponse>`

```ts
export interface SendMessageResponse {
  messageId: Guid;
  clientMessageId: Guid | null;
  deliveryStatus: DeliveryStatus;
  success: boolean;
  errorMessage: string | null;
  message: Message;
}
```

The authoritative `Message` includes immutable product snapshots and delivery parts:

```ts
export interface MessageProductAttachment {
  id: Guid;
  productId: Guid;
  productName: string;
  price: number;
  currencyCode: string;
  imageUrl: string;
  productUrl: string;
  sortOrder: number;
  createdAt: IsoDateTime;
}

export interface MessageDeliveryPart {
  id: Guid;
  kind: 'text' | 'product_carousel';
  providerMessageId: string | null;
  deliveryStatus: DeliveryStatus;
  attemptCount: number;
  errorMessage: string | null;
  createdAt: IsoDateTime;
  updatedAt: IsoDateTime;
}
```

For a mixed send, Instagram receives text first and one Generic Template carousel second. The two provider deliveries remain one logical TagerAI message. `data.success` is false if any delivery part fails, and the frontend should retain successful parts while showing the failed part.

Picker endpoint:

```http
GET /api/products?status=active&search=jacket&page=1&pageSize=25
```

Use `isShareable` and `shareErrorCode` to disable image-less products. Historical cards must render from `productAttachments`; do not re-fetch mutable product data.

Successful provider send:

```json
{
  "success": true,
  "data": {
    "messageId": "779b4622-53d6-4fd7-bfd8-e8ef7e7e4bc3",
    "clientMessageId": "9526553d-7559-4ac4-a40a-e295446721bf",
    "deliveryStatus": "sent",
    "success": true,
    "errorMessage": null
  },
  "errors": []
}
```

Provider/channel failure can still return HTTP `200` because the message row was created successfully:

```json
{
  "success": true,
  "data": {
    "messageId": "779b4622-53d6-4fd7-bfd8-e8ef7e7e4bc3",
    "clientMessageId": "9526553d-7559-4ac4-a40a-e295446721bf",
    "deliveryStatus": "failed",
    "success": false,
    "errorMessage": "The Instagram channel must be reconnected."
  },
  "errors": []
}
```

Always inspect both the outer `GeneralResult.success` and inner `data.success`.

Recommended optimistic-send algorithm:

1. Generate one `clientMessageId`.
2. Insert a local optimistic agent message with `deliveryStatus='pending'`.
3. POST the request.
4. Reconcile the optimistic row by `clientMessageId` with the returned `messageId` and status.
5. Also reconcile `ReceiveMessage` by `message.id` or `clientMessageId`; the event and HTTP response may arrive in either order.
6. Never append both copies.

The backend stores `clientMessageId` with a tenant-scoped unique index. Repeating the same request returns the existing message instead of sending another Instagram message.

### 4.3 Retry a failed outbound message

```http
POST /api/messages/{messageId}/retry
```

There is no request body. Response is `GeneralResult<SendMessageResponse>`.

Rules:

- Only a tenant-owned agent message can be retried.
- Only failed delivery parts are returned to `pending` and sent again.
- Successful text or carousel parts are never duplicated.
- Calling retry for a message that is no longer failed returns its current state without sending it again.
- Missing, customer-owned, or cross-tenant message IDs return `404` with code `MessageNotFound`.

## 5. Channel Endpoints Used by Inbox

### 5.1 List channels

```http
GET /api/channels
```

Response: `GeneralResult<Channel[]>`

```ts
export interface Channel {
  id: Guid;
  type: string;
  externalAccountId: string;
  displayName: string;
  status: ChannelStatus;
  tokenExpiresAt: IsoDateTime | null;
  createdAt: IsoDateTime;
}
```

`displayName` contains provider metadata such as the Instagram username and falls back to `externalAccountId`, so it is always safe to display. A tenant may have multiple accounts of the same provider type. Render each account independently and always keep a separate Add Instagram account action.

Disable message sending and show a reconnect action only when the open conversation's own channel is not `connected`. Another unhealthy account must not disable a healthy conversation.

### 5.2 Start Instagram connection

```http
POST /api/channels/instagram/connect
```

Response:

```json
{
  "success": true,
  "data": {
    "authorizationUrl": "https://www.instagram.com/oauth/authorize?..."
  },
  "errors": []
}
```

Navigate the browser to `authorizationUrl`. The backend callback completes OAuth, subscribes required webhooks, encrypts the token, and redirects to the configured frontend completion URL with one of:

```text
?instagram=connected
?instagram=error&error=invalid_oauth_state
?instagram=error&error=instagram_account_already_connected
?instagram=error&error=instagram_connection_failed
```

`instagram_account_already_connected` means that professional account already belongs to another tenant in TagerAI. Do not reveal or attempt to infer the other tenant; ask the user to disconnect the account from its current store or choose another professional account.

After returning, call `GET /api/channels` instead of trusting query parameters as the final channel state.

## 6. SignalR Contract

Hub URL:

```text
/hubs/inbox
```

Install the Angular/JavaScript client:

```bash
npm install @microsoft/signalr
```

Connection example:

```ts
import {
  HubConnection,
  HubConnectionBuilder,
  LogLevel,
} from '@microsoft/signalr';

const connection: HubConnection = new HubConnectionBuilder()
  .withUrl(`${apiOrigin}/hubs/inbox`, {
    accessTokenFactory: () => authStore.accessToken(),
  })
  .withAutomaticReconnect([0, 2_000, 10_000, 30_000])
  .configureLogging(LogLevel.Information)
  .build();
```

`apiOrigin` means `https://localhost:7037`, not the `/api` REST base.

The client does not join a group manually. On connection, the server reads `tenant_id` from the JWT and adds the connection to that tenant's private group. A missing tenant claim aborts the connection.

Register all handlers before calling `connection.start()`.

### 6.1 `ReceiveMessage`

```ts
export interface ReceiveMessageEvent {
  message: Message;
  conversation: ConversationSummary;
  totalUnreadCount: number;
  channelUnreadCount: number;
}
```

This event is emitted for persisted inbound messages and for outbound send results. Handling:

- Upsert the message by `message.id`.
- Reconcile an optimistic outbound row by `message.clientMessageId`.
- Upsert the conversation summary by `conversation.id`.
- Re-sort the inbox by `lastMessageAt DESC`.
- Replace the global unread badge with `totalUnreadCount`.
- Replace the matching channel badge with `channelUnreadCount`.
- When a channel filter is active, insert/reorder the conversation only if `conversation.channelId` matches. Events from other channels still update the tenant-wide total.
- Do not increment counts locally when an authoritative total is provided.

### 6.2 `MessageStatusChanged`

```ts
export interface MessageStatusChangedEvent {
  messageId: Guid;
  conversationId: Guid;
  channelId: Guid;
  deliveryStatus: DeliveryStatus;
  changedAt: IsoDateTime;
}
```

Update the matching message only. Delivery normally advances through:

```text
pending -> sent -> delivered -> read
```

`failed` is terminal until the retry endpoint is called.

### 6.3 `ConversationRead`

Payload is `ConversationRead`:

```json
{
  "conversationId": "b3ca0451-7bc2-47bc-b602-118e1647bb2e",
  "channelId": "8bc04bac-e271-40ec-a2b1-45645b3320a5",
  "totalUnreadCount": 5,
  "channelUnreadCount": 2
}
```

Set that conversation's unread count to zero, replace the global unread total, and replace the matching channel unread total. This keeps filters and multiple browser tabs synchronized.

### 6.4 `ChannelStatusChanged`

```ts
export interface ChannelStatusChangedEvent {
  channelId: Guid;
  status: ChannelStatus;
}
```

Update cached channel state and any open conversation using that channel. Disable send controls when status is not `connected`.

### Reconnection and missed events

The backend currently uses in-memory SignalR and does not replay missed events. After `onreconnected`:

1. Reload the first conversation page.
2. Reload tenant-wide and selected-channel unread counts.
3. If a chat is open, reload its details and newest message page.
4. Refresh channels and merge by IDs to preserve unsent optimistic rows.

The deployment must remain single-instance until a Redis backplane is introduced.

## 7. Recommended Angular Data Flow

### Inbox startup

1. Start the authenticated SignalR connection and register handlers.
2. In parallel, request conversation page 1, unread counts, and channels. Pass the selected `channelId` to both Inbox requests.
3. Merge REST results with any events received during initial loading.
4. Use entity maps keyed by GUID, then derive ordered arrays for rendering.

### Open conversation

1. Route to `/inbox/:conversationId`.
2. Fetch conversation details and the newest message page in parallel.
3. If unread count is positive and the chat is actually visible, call the read endpoint.
4. Set local unread state from the read response; do not wait for Instagram synchronization.
5. Scroll to the newest message after initial render.

### Load older messages

1. Save the top visible message ID and offset.
2. Request `before=nextCursor`.
3. Deduplicate by message ID and prepend.
4. Restore the saved scroll anchor.

### Realtime while viewing a chat

- Append/upsert a `ReceiveMessage` only when its conversation matches the open chat.
- Still update the tenant unread total for every event. Update the filtered list and channel count only when the event belongs to the selected channel.
- Mark the conversation read only when the route is active and the document is visible; avoid read requests from hidden tabs.

## 8. HTTP Error Handling

Expected application errors use `GeneralResult<T>`:

```json
{
  "success": false,
  "data": null,
  "errors": [
    {
      "type": "NotFound",
      "code": "ConversationNotFound",
      "message": "Conversation was not found."
    }
  ]
}
```

Frontend policy:

| HTTP status | Behavior |
|---|---|
| `400` | Display validation feedback; invalid message cursor should reset history pagination. |
| `401` | Refresh the access token once, reconnect SignalR, then retry the request. If refresh fails, sign out. |
| `404` | Remove stale conversation/message state and return to the inbox where appropriate. |
| `429` | Respect `Retry-After` when present; do not retry in a tight loop. |
| `500` | Show a recoverable error state and retain optimistic drafts/messages for manual retry. |

Unhandled server exceptions use `application/problem+json`, not `GeneralResult<T>`:

```json
{
  "type": "about:blank",
  "title": "An unexpected error occurred",
  "status": 500,
  "instance": "/api/conversations/...",
  "traceId": "..."
}
```

Do not build UI logic around validation error codes that are not explicitly listed in this document; use HTTP status, error type, and message.

## 9. Frontend Acceptance Checklist

### M-02

- Conversation page loads, paginates, deduplicates, and reorders on realtime events.
- Global and per-conversation unread counts remain synchronized across tabs.
- Opening a visible unread conversation resets local unread state and queues Instagram seen state.
- Empty, loading, unauthorized, disconnected-channel, and retryable error states are implemented.
- Tenant switch clears all old tenant state and reconnects SignalR.

### M-03

- Newest message page renders oldest-to-newest.
- Older history prepends without scroll jumps or duplicate messages.
- Text sends use one stable `clientMessageId` per logical message.
- HTTP responses and SignalR events reconcile without duplicate bubbles.
- Delivery states update through `pending`, `sent`, `delivered`, `read`, and `failed`.
- Failed outbound messages expose retry.
- SignalR reconnection triggers REST reconciliation because events are not replayed.

## 10. Current Boundaries

- Text sending is the only supported outbound content type for M-03.
- Conversation search, filtering, assignment, resolve, and snooze commands are not exposed by the current inbox controller.
- Automated backend tests and the Redis SignalR backplane remain deferred technical debt.
- Instagram delivery/read behavior must still be smoke-tested with Meta test users and an approved professional account.
