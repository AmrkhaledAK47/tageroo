# SYS-03 Learning Journey: From an Instagram DM to the Inbox

This guide explains the architecture added for SYS-03, why each part exists, how the pieces collaborate, and what should come next. Read it in order the first time. The system becomes much easier to understand when you follow one message from Instagram all the way to the Angular Inbox.

## 1. The Problem We Needed to Solve

Before SYS-03, the database could store channels, customers, conversations, and messages, but the platform did not have a reliable end-to-end path for Instagram messaging.

The product needs to support this flow:

1. A merchant connects their Instagram professional account.
2. Instagram sends a webhook when a customer sends a DM.
3. TagerAI verifies that request, identifies the merchant tenant, stores the message, and updates the conversation.
4. Every open Inbox screen for that tenant receives a real-time event.
5. An agent can read history, send a reply, see delivery status, and retry a failed message.

The non-negotiable rule is tenant isolation: a message for Store A must never appear in Store B's API result or SignalR group.

## 2. The Architecture at a Glance

```mermaid
flowchart LR
    Meta["Instagram / Meta"] -->|"signed webhook"| Webhook["InstagramWebhookController"]
    Webhook -->|"verify HMAC"| Delivery[("webhook_deliveries")]
    Delivery --> Worker["WebhookDeliveryWorker"]
    Worker --> Processor["WebhookDeliveryService"]
    Processor --> Tenant["Resolve channel -> tenant"]
    Tenant --> Orchestrator["WebhookOrchestrator"]
    Orchestrator --> Db[("customers / conversations / messages")]
    Orchestrator --> Hub["InboxHubService"]
    Hub --> Clients["Tenant SignalR group"]

    Agent["Angular Inbox"] -->|"JWT REST"| InboxApi["ConversationsController"]
    InboxApi --> InboxService["InboxService"]
    InboxService --> Db

    Agent -->|"send reply"| Outbound["OutboundMessageService"]
    Outbound --> Meta
    Outbound --> Db
    Outbound --> Hub
```

The important design choice is that an HTTP controller does not perform all business work itself. Controllers translate HTTP into an application call. The BLL owns workflows. The DAL owns database persistence. This keeps the API layer small and makes future channel providers easier to add.

## 3. Step Zero: Configuration and Secret Boundaries

### What changed

`InstagramSettings` now contains the complete runtime configuration shape:

- OAuth authorization and token URLs.
- Graph API base URL.
- OAuth callback URL and frontend completion URL.
- Required scopes.
- Webhook verification token.
- AES-GCM encryption key.
- OAuth state lifetime.

The tracked `appsettings.json` now contains empty values for the sensitive fields. Development values were moved to the API project's user-secrets store. The API project now has a `UserSecretsId`.

See [InstagramSettings.cs](../TagerAI.BLL/Settings/InstagramSettings.cs), [ServiceExtension.cs](../TagerAI.BLL/ServiceExtension/ServiceExtension.cs), and [appsettings.json](../TagerAI.API/appsettings.json).

### Why this matters

Source control is good at preserving history. That is exactly why secrets do not belong in it. A leaked Meta app secret lets another party impersonate your application when validating webhook signatures or exchanging OAuth codes.

`ValidateOnStart()` prevents a partially configured production deployment from quietly starting. It fails early instead of accepting webhooks that cannot be verified or storing tokens that cannot be encrypted.

### Local setup

The required development keys are:

```powershell
dotnet user-secrets set "Instagram:AppId" "..." --project .\TagerAI.API\TagerAI.API.csproj
dotnet user-secrets set "Instagram:AppSecret" "..." --project .\TagerAI.API\TagerAI.API.csproj
dotnet user-secrets set "Instagram:WebhookVerifyToken" "..." --project .\TagerAI.API\TagerAI.API.csproj
dotnet user-secrets set "Instagram:TokenEncryptionKey" "<Base64 32-byte key>" --project .\TagerAI.API\TagerAI.API.csproj
```

The old Meta credential was moved but deliberately not rotated because that was accepted technical debt. It still must be rotated before production use.

## 4. Step One: Design the Data Before Writing Services

The inbox must survive retries, restarts, duplicate webhooks, and a page refresh. That requires data-model changes before controller work.

### New operational tables

| Table | Purpose | Important fields |
|---|---|---|
| `webhook_deliveries` | Durable inbox for provider webhooks | provider, body hash, raw JSON, status, attempts, lease, retry time, error |
| `channel_oauth_states` | One-time binding between OAuth callback and tenant/user | tenant, user, provider, hashed state, expiry, consumed time |

The entity models are [WebhookDelivery.cs](../TagerAI.DAL/Data/Models/Messaging/WebhookDelivery.cs) and [ChannelOAuthState.cs](../TagerAI.DAL/Data/Models/Messaging/ChannelOAuthState.cs). Their Fluent API configurations are separate files under `Data/Configurations/Messaging`, following the existing DAL convention.

### Message and Inbox changes

`messages` gained:

- `client_message_id`: a GUID generated by the frontend before sending.
- `last_error`: a readable failure reason for the retry UI.

The migration adds three important indexes:

| Index | Why it exists |
|---|---|
| `(tenant_id, conversation_id, channel_message_id)` unique when channel ID exists | A Meta retry cannot insert the same incoming message twice. |
| `(tenant_id, client_message_id)` unique when client ID exists | A browser/API retry cannot send the same agent message twice. |
| `(tenant_id, conversation_id, created_at DESC, id DESC)` | Conversation history can load efficiently in cursor order. |

The conversation index `(tenant_id, last_message_at DESC, id DESC)` supports the Inbox list sorted by recent activity.

The additive migration is [CompleteSys03InboxBackend.cs](../TagerAI.DAL/Migrations/20260711114316_CompleteSys03InboxBackend.cs). It preserves the existing `InitialCreate` baseline rather than rewriting history.

### Lesson: application idempotency and database idempotency are different

Checking whether a message exists in C# is useful, but it is not enough. Two requests can both check before either inserts. The database unique constraint is the final authority that prevents the race condition.

## 5. Step Two: Connect Instagram with OAuth Safely

### The connect flow

```mermaid
sequenceDiagram
    participant UI as Angular settings page
    participant API as ChannelsController
    participant BLL as InstagramConnectionService
    participant Meta as Instagram OAuth

    UI->>API: POST /api/channels/instagram/connect (JWT)
    API->>BLL: StartAsync(tenantId, userId)
    BLL->>BLL: generate random state, store SHA-256 hash with expiry
    BLL-->>UI: authorizationUrl
    UI->>Meta: redirect merchant to authorizationUrl
    Meta->>API: GET callback?code=...&state=...
    API->>BLL: CompleteAsync(code, state)
    BLL->>BLL: consume one-time state
    BLL->>Meta: exchange code and discover account
    BLL->>Meta: subscribe account to configured webhook fields
    BLL->>BLL: encrypt token
    BLL->>DB: create/update tenant channel
    API-->>UI: redirect to configured frontend completion URL
```

The public HTTP surface is in [ChannelsController.cs](../TagerAI.API/Controllers/ChannelsController.cs). The business workflow is in [InstagramConnectionService.cs](../TagerAI.BLL/Services/Channels/InstagramConnectionService.cs).

The frontend never receives the Instagram access token or calls `/{ig-user-id}/subscribed_apps`. `InstagramGraphApiClient` performs that server-to-server request using an `Authorization: Bearer` header, validates Meta's `{ "success": true }` response, and only then allows the channel to be marked connected. The subscribed fields are configuration (`Instagram:SubscribedWebhookFields`), currently `messages` and `messaging_seen`, so changing the subscription does not require a frontend release.

### Why OAuth state is stored and hashed

The `state` parameter is not decoration. It prevents an attacker from completing an OAuth callback that was initiated for another tenant or user.

We generate a random value, send the raw value to Meta, store only its SHA-256 hash, require it to be unexpired and unused, then mark it consumed. Hashing means the database does not store a reusable callback credential in plaintext.

### Why tokens are encrypted

Instagram access tokens are credentials. A database backup, SQL log, or accidental admin query should not reveal them.

[AesGcmChannelTokenProtector.cs](../TagerAI.BLL/Services/Channels/AesGcmChannelTokenProtector.cs) uses AES-256-GCM:

- A fresh 12-byte nonce is generated for every encryption operation.
- GCM creates a 16-byte authentication tag.
- The stored format is versioned as `v1.<base64 payload>`.

The version prefix gives us an upgrade path. If we later change cryptography, we can add `v2` support instead of guessing how an old value was protected.

Existing plaintext tokens are intentionally not silently used. The refresh worker marks them `expired`, notifies owners, and requires a secure reconnect.

## 6. Step Three: Make Webhooks Durable

### The old risk

Processing the full webhook inside the controller is tempting:

```text
receive request -> parse -> database writes -> SignalR -> return 200
```

But that path breaks down when Meta retries, the database is slow, a process restarts mid-request, or a payload contains many events. Meta expects a quick response. A reliable backend needs to acknowledge only after it has durably accepted the work.

### The new flow

1. [InstagramWebhookController.cs](../TagerAI.API/Controllers/InstagramWebhookController.cs) reads the exact request bytes and validates `X-Hub-Signature-256`.
2. Invalid requests return `403` immediately.
3. Valid requests are stored in `webhook_deliveries` with a SHA-256 body hash.
4. The endpoint returns `200` after the database accepts the delivery. A duplicate body also returns `200` because Meta should stop retrying it.
5. [WebhookDeliveryWorker.cs](../TagerAI.API/BackgroundServices/WebhookDeliveryWorker.cs) polls for work and leases one delivery.
6. [WebhookDeliveryService.cs](../TagerAI.BLL/Services/Channels/WebhookDeliveryService.cs) parses and processes it.
7. A successful delivery becomes `completed`; a failure is retried with bounded backoff and eventually becomes `dead_letter`.

### Why HMAC must use raw bytes

An HMAC is computed over bytes, not an abstract JSON object. Parsing JSON then serializing it again can change whitespace, property order, or encoding and therefore changes the signature. [HmacValidator.cs](../TagerAI.API/Validators/HmacValidator.cs) reads the raw body bytes before producing the string used for JSON parsing.

### Leasing in plain language

The worker marks a row `processing` with a random `lease_id` and a `lease_expires_at` time. If a worker crashes, another worker can reclaim the row after the lease expires.

This implementation is appropriate for the accepted single-instance deployment. Before multiple API instances are allowed, strengthen the claim operation with database-level locking such as `FOR UPDATE SKIP LOCKED` and add the Redis SignalR backplane.

## 7. Step Four: Resolve the Tenant Before Business Reads

Incoming webhooks do not contain a TagerAI JWT. They cannot start with the normal request tenant context.

The controlled exception is the channel lookup:

```text
provider external account ID -> Channel -> Channel.TenantId -> UseTenant(tenantId)
```

`WebhookDeliveryService` performs the intentional global channel lookup. Once it finds the channel, downstream message work runs with the resolved tenant. `WebhookOrchestrator` uses `using var tenantScope = _currentTenantAccessor.UseTenant(tenantId)` so the temporary context is always restored.

This is very different from disabling all tenant filtering for webhook endpoints. The lookup is narrow, documented, and exists only to establish the tenant boundary.

The current project enforces tenant isolation primarily through the current-tenant accessor and EF Core global query filters. PostgreSQL RLS is a broader SYS-01 hardening concern and is not added by this SYS-03 migration.

## 8. Step Five: Turn Provider Payloads into Domain Events

Providers should not leak raw Meta JSON across the application. [InstagramProvider.cs](../TagerAI.BLL/Services/Channels/Providers/InstagramProvider.cs) converts payloads into normalized DTOs:

- `incoming_message`
- `message_status`

The application then has provider-neutral concepts such as `IncomingMessageDto` and `MessageStatusUpdateDto`. Adding WhatsApp later should mean writing a new provider that produces the same normalized contracts, not rewriting the Inbox service.

### Incoming message workflow

`WebhookOrchestrator` coordinates the domain work:

1. Resolve the tenant channel.
2. Find or create the customer by their external channel identity.
3. Find or create the conversation.
4. Persist the message only if the channel message ID is new.
5. Update preview, last-message time, and unread count.
6. Save changes.
7. Publish a tenant-scoped SignalR event.

This orchestrator is intentionally a BLL service because it describes a business workflow, not an HTTP request or SQL query.

### Delivery and read receipts

[MessageStatusService.cs](../TagerAI.BLL/Services/Channels/MessageStatusService.cs) maps provider delivery/read events back to stored messages. It only moves status forward:

```text
pending -> sent -> delivered -> read
```

That protects the UI from a late event incorrectly changing `read` back to `delivered`.

## 9. Step Six: Build the Inbox Read Model First

An Inbox frontend needs more than a `messages` table. It needs purpose-built reads.

The routes in [ConversationsController.cs](../TagerAI.API/Controllers/ConversationsController.cs) are:

| Route | What the frontend uses it for |
|---|---|
| `GET /api/conversations` | The M-02 conversation list. |
| `GET /api/conversations/unread-count` | Navigation badge. |
| `GET /api/conversations/{id}` | M-03 thread header and customer context. |
| `GET /api/conversations/{id}/messages` | Paginated message history. |
| `PUT /api/conversations/{id}/read` | Clear unread state when an agent opens a thread. |
| `POST /api/conversations/{id}/messages` | Send agent text with client idempotency. |
| `POST /api/messages/{id}/retry` | Retry a failed outbound message. |

[InboxService.cs](../TagerAI.BLL/Services/Channels/InboxService.cs) owns cursor pagination and result mapping. It returns message pages in oldest-to-newest order because a chat UI renders oldest at the top and newest at the bottom.

### Why cursor pagination for messages

Page number pagination moves when new messages arrive. For example, the contents of page 2 can shift while a user is reading page 1.

The message API uses an opaque cursor containing the last message timestamp and ID. The frontend sends `before=<nextCursor>` to fetch older history. The frontend must never parse or construct this cursor itself.

### Why `clientMessageId` belongs in the request

The frontend creates one GUID before an optimistic send. If the browser retries because the network response was lost, it sends the same GUID. The backend returns the already-created message instead of producing a second Instagram DM.

## 10. Step Seven: Deliver Outbound Messages Safely

[OutboundMessageService.cs](../TagerAI.BLL/Services/Channels/OutboundMessageService.cs) follows this sequence:

1. Check whether the tenant already has the submitted `clientMessageId`.
2. Validate the conversation and channel belong to the current tenant.
3. Persist an initial `pending` message.
4. Decrypt the connected channel token.
5. Call the provider.
6. Store Meta's `channel_message_id` and mark the message `sent` or `failed`.
7. Update conversation preview and last activity.
8. Publish `ReceiveMessage` and `MessageStatusChanged` events.

The provider retries HTTP 429 rate limits using `1, 2, 4, 8, 16, 30` seconds and honors a `Retry-After` value when Meta provides one.

If the channel token is unprotected or the channel is expired, the send is not attempted. The message becomes failed and the UI can show the reconnect/retry state.

## 11. Step Eight: Push Changes with SignalR

The backend hub is `/hubs/inbox`.

### Authentication detail that often surprises people

Browser WebSocket connections cannot always send a normal `Authorization` header. SignalR's JavaScript client uses `accessTokenFactory`, which puts the JWT in an `access_token` query value for WebSockets and Server-Sent Events.

[Program.cs](../TagerAI.API/Program.cs) accepts that query value only when the request path starts with `/hubs/inbox`. It does not accept query-string JWTs for ordinary API endpoints.

The hub derives the group from the authenticated `tenant_id` claim. The client never supplies a tenant ID to join.

### Events the Angular frontend must handle

| Event | Meaning |
|---|---|
| `ReceiveMessage` | Upsert the conversation, move it to the top, render the new message, and update total unread count. |
| `MessageStatusChanged` | Update the chip/icon for an optimistic or existing message. |
| `ConversationRead` | Reset the conversation's unread badge and update the navigation count. |
| `ChannelStatusChanged` | Show that a reconnect is required. |

The event implementation is [InboxHubService.cs](../TagerAI.API/Hubs/InboxHubService.cs). The complete frontend-facing contract is also documented in [SYS03_INBOX_CONTRACT.md](SYS03_INBOX_CONTRACT.md).

## 12. Step Nine: Handle Token Expiry as a Background Concern

Tokens expire even when no agent is logged in. That is why refresh cannot live in a controller.

[ChannelTokenRefreshWorker.cs](../TagerAI.API/BackgroundServices/ChannelTokenRefreshWorker.cs) runs at startup and every 12 hours. [ChannelTokenRefreshService.cs](../TagerAI.BLL/Services/Channels/ChannelTokenRefreshService.cs) then:

1. Finds legacy plaintext channel tokens and marks them expired.
2. Finds protected tokens that expire within seven days.
3. Refreshes them through the provider.
4. Encrypts and saves the replacement.
5. Marks a failed refresh as expired.
6. Creates owner notifications and broadcasts `ChannelStatusChanged`.

This separation is important: scheduled work belongs in a hosted worker, while the business rule for refreshing and expiring channels belongs in the BLL service.

## 13. How the Layers Stay Clean

| Layer | Responsibility in SYS-03 | Examples |
|---|---|---|
| API | HTTP, SignalR, middleware, hosted worker scheduling | controllers, hub service, workers |
| BLL | business workflows and provider-neutral contracts | OAuth flow, inbox queries, orchestrator, token protection |
| DAL | entities, EF mappings, indexes, repositories, migrations | delivery/OAuth tables, message indexes, repositories |
| Common | shared primitives with no web/database behavior | `GeneralResult<T>`, tenant accessor, cursor page |

Notice the direction of dependency:

```text
API -> BLL -> DAL -> Common
API -> BLL -> Common
DAL -> Common
```

The API composes dependencies in `Program.cs`. The BLL does not know about controllers or `HttpContext`. The DAL does not know about Meta or SignalR.

## 14. Manual Verification Already Performed

The implementation was checked locally with Aspire and PostgreSQL:

- The solution builds with zero errors.
- EF reports no pending model changes.
- The additive migration created `webhook_deliveries`, `channel_oauth_states`, indexes, and unique constraints.
- An invalid signed webhook returned `403`.
- A valid signed webhook returned `200`, persisted one message, and reached `completed` in `webhook_deliveries`.
- Sending the same valid payload twice created one delivery and one message.
- SignalR negotiation returned `401` without a token and `200` using the hub `access_token` query value.
- Authenticated Inbox and Channel endpoints returned successful envelopes.
- Legacy seeded plaintext channel tokens were marked `expired` as designed.

Automated tests are intentionally deferred, so these checks are not a substitute for a proper test suite.

## 15. Runbook for Development

Start Aspire:

```powershell
dotnet run --project .\TagerAI.API.AppHost\TagerAI.AppHost.csproj
```

Create or update the migration after a model change:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef migrations add YourMigrationName --project .\TagerAI.DAL\TagerAI.DAL.csproj --startup-project .\TagerAI.API\TagerAI.API.csproj --context AppDbContext --output-dir Migrations
```

Check that the model and migration agree:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef migrations has-pending-model-changes --project .\TagerAI.DAL\TagerAI.DAL.csproj --startup-project .\TagerAI.API\TagerAI.API.csproj --context AppDbContext
```

Use Scalar at `https://localhost:7037/scalar` to inspect the REST API. Do not use a real production Meta account until the application, callback URL, webhook URL, and approved scopes are configured in Meta.

## 16. What Should We Do Next?

### Next product work: M-02 Unified Inbox frontend

Start M-02 now. The backend contract is ready.

1. Create an Angular `InboxApiService` for `GET /api/conversations` and `GET /api/conversations/unread-count`.
2. Create an `InboxSignalRService` that uses `accessTokenFactory` and automatic reconnect.
3. Render conversation rows with customer identity, preview, relative time, and unread count.
4. On `ReceiveMessage`, upsert the conversation and move it to the top without refetching the whole list.
5. On `ConversationRead`, update the row and navigation unread badge.

### Then implement M-03 Real-time Chat

1. Route from a conversation row to the thread ID.
2. Load details, then the newest message page.
3. Load older messages when the user scrolls upward using `nextCursor`.
4. Create an optimistic message using `clientMessageId` before the send response returns.
5. Reconcile the optimistic item from `ReceiveMessage` and `MessageStatusChanged`.
6. Display a retry action only for `failed` messages.

### Engineering hardening after the frontend works

Prioritize these in this order:

1. `SYS03-TEST-01`: Add unit tests and PostgreSQL/SignalR integration tests.
2. `SYS03-SEC-01`: Rotate the Meta app secret. Moving it out of the repository reduces future exposure but does not erase Git history.
3. `SYS03-META-01`: Run OAuth, real inbound DM, outbound reply, delivery receipt, and read receipt tests with Meta test users and then an approved professional account.
4. `SYS03-TECH-01`: Add a Redis SignalR backplane and strengthen worker leasing before deploying more than one API instance.
5. Revisit PostgreSQL RLS as SYS-01 defense-in-depth, especially before allowing direct reporting or background database access outside the normal EF tenant filters.

## 17. The Main Takeaways

- Persist first, process second: durable webhook delivery is more reliable than long controller work.
- Derive tenancy from trusted data: webhook tenant context comes from the registered channel, not request input.
- Use database constraints for correctness under concurrency.
- Treat external tokens as encrypted credentials, not normal strings.
- Put long-running and scheduled work in hosted workers, not controllers.
- Define the frontend contract before building the frontend. REST returns the initial state; SignalR keeps it fresh.
- Build the simple version intentionally, then document the exact conditions under which it must be hardened.
