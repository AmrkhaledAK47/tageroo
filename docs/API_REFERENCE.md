# API Reference

Covers conventions, authentication, the standard error envelope, and every endpoint currently implemented. For the request pipeline and middleware order see [ARCHITECTURE.md](./ARCHITECTURE.md).

> **Note:** The API is under active development. Endpoints marked 🚧 are planned but not yet built.

---

## 1. Base URL & Environments

| Environment | Base URL |
|-------------|----------|
| Local (via Aspire) | `http://localhost:5000` (configurable in `appsettings.json` → `ApiBaseUrl`) |
| Frontend (CORS origin) | `http://localhost:4200` (Angular dev) |

OpenAPI + Scalar UI are available in Development at `/openapi/v1.json` and the Scalar page.

## M-21 Product Messages

`POST /api/conversations/{conversationId}/messages` accepts backward-compatible optional text plus `productIds`:

```json
{
  "clientMessageId": "9526553d-7559-4ac4-a40a-e295446721bf",
  "content": "These are available.",
  "productIds": ["1c17f978-020b-4f68-a9a2-c41f2729d361"]
}
```

At least text or one product is required. One through ten distinct active tenant products are allowed, and every selected product requires a public HTTPS image. Message responses, history, and `ReceiveMessage` expose immutable `productAttachments` and per-provider `deliveryParts`.

The authenticated picker reuses `GET /api/products?status=active&search=...`. `GET /api/public/stores/{tenantSlug}/products/{productId}` is anonymous and returns active storefront display data only. See [M21_ATTACH_PRODUCT_IN_CHAT_IMPLEMENTATION_PLAN.md](./M21_ATTACH_PRODUCT_IN_CHAT_IMPLEMENTATION_PLAN.md) for full contracts and errors.

---

## 2. Standard Response Envelope

**Every** API response uses `GeneralResult<T>`:

### Success
```json
{
  "success": true,
  "data": { ... },
  "errors": []
}
```

### Failure
```json
{
  "success": false,
  "data": null,
  "errors": [
    {
      "type": "Conflict",
      "code": "Auth.Register.Email.AlreadyRegistered",
      "message": "EmailAlreadyRegistered"
    }
  ]
}
```

### Error types
| `type` | HTTP context |
|--------|--------------|
| `Validation` | 400 — bad request / model-state / FluentValidation failure |
| `Unauthorized` | 401 |
| `NotFound` | 404 |
| `Conflict` | 409 |
| `Failure` | 500 (or wherever a generic failure occurs) |

Uncaught exceptions are wrapped by `ExceptionHandlingMiddleware` into RFC 7807 `ProblemDetails` (with `traceId`); `Detail` is only populated in Development.

### Rate limiting
Auth endpoints are rate-limited **per IP** to 5 requests / 15 minutes (`auth-ip-limit` policy). Exceeding returns 429 with:
```json
{
  "success": false,
  "data": false,
  "errors": [{ "type": "Validation", "code": "RateLimitExceeded", "message": "Too many requests. Please try again later." }]
}
```
`refresh-token`, `logout`, and `confirm-email` are exempt (`[DisableRateLimiting]`).

---

## 3. Authentication

### Token model
- **Access token:** JWT, 15-min expiry. Claims: `NameIdentifier` (userId), `Email`, `Name`, `Jti`, `platform_role`, `tenant_id`, `tenant_role`.
- **Refresh token:** opaque random string, 7-day expiry, **rotated on every use**, SHA-256 hashed in DB.
- Send access token on every protected request: `Authorization: Bearer <token>`.
- Role claim type is `"platform_role"`. Tenant role is a separate `"tenant_role"` claim.

### Two-tier roles
- **Platform role:** `Admin` | `Merchant`
- **Tenant role:** `Owner` | `Agent` | `Viewer`

---

## 4. Endpoints — Auth (`/api/auth`)

All auth endpoints are rate-limited unless noted.

### POST `/api/auth/register`
Create a merchant account. Atomically creates `ApplicationUser` + `Tenant` + `TenantMembership` (Owner) + default `TenantFeature` rows. Sends a verification email; **no tokens returned until email is confirmed.**

**Request** — `RegisterRequestDto`:
```jsonc
{
  "name": "My Store",          // min 2
  "email": "me@example.com",
  "password": "password123",   // min 8
  "phoneNumber": "+201000000000",
  "storeName": "My Store",     // min 2, max 255
  "slug": "my-store"           // ^[a-z0-9-]+$, min 2, max 100, unique
}
```
**Responses:** `201` created (empty access/refresh — confirm email first) · `409` email already registered · `400` validation/identity error.

### POST `/api/auth/login`
**Request** — `LoginRequestDto`:
```jsonc
{
  "email": "me@example.com",
  "password": "password123",
  "tenantId": null              // optional; null = first active membership
}
```
**Responses:** `200` with tokens · `401` invalid credentials / account locked / email not confirmed.

Returns `AuthResponseDto`:
```jsonc
{
  "accessToken": "eyJ...",
  "refreshToken": "<opaque>",
  "expiresAt": "2026-07-08T12:15:00Z",
  "user": {
    "id": "<guid>",
    "name": "My Store",
    "email": "me@example.com",
    "platformRole": "Merchant",
    "tenantId": "<guid>",
    "tenantRoles": ["Owner"]
  }
}
```

### POST `/api/auth/refresh-token`  *(not rate-limited)*
**Request** — `RefreshTokenDTO`: `{ "refreshToken": "<opaque>" }`
**Responses:** `200` new token pair (old token revoked) · `401` invalid/expired/reused.
> **Reuse detection:** presenting an already-revoked token revokes **all** sessions for the user.

### POST `/api/auth/logout`  *(not rate-limited)*
**Request:** `{ "refreshToken": "<opaque>" }` → `200 { success: true, data: true }`. Idempotent.

### POST `/api/auth/forgot-password`
**Request:** `{ "email": "me@example.com" }` → always `200` (never reveals whether email exists). Sends reset email if user exists.

### POST `/api/auth/reset-password`
**Request** — `ResetPasswordDTO`:
```jsonc
{
  "email": "me@example.com",
  "resetToken": "<token-from-email>",
  "newPassword": "...",
  "confirmNewPassword": "..."
}
```
**Responses:** `200` · `400` mismatch/identity error · `404` user not found. Revokes all sessions on success.

### GET `/api/auth/confirm-email`  *(not rate-limited)*
**Query:** `?token=<base64url>&email=<email>`
**Responses:** `200` confirmed · `400` invalid token / user not found.

---

## 5. Endpoints — Tenant (`/api/tenants`)  🔒 Authorize

### GET `/api/tenants/my`
Returns all tenants the current user is a member of.
**Response:** `GeneralResult<List<TenantSummaryDto>>`:
```jsonc
[{
  "id": "<guid>",
  "storeName": "My Store",
  "slug": "my-store",
  "status": "active",
  "role": "Owner",
  "createdAt": "2026-07-01T00:00:00Z"
}]
```

### POST `/api/tenants`
Create an additional tenant for the current user (they become Owner). Seeds default feature flags. Returns a fresh token pair scoped to the new tenant.
**Request** — `CreateTenantRequestDto`:
```jsonc
{ "storeName": "Second Store", "phoneNumber": "...", "slug": "second-store" }
```
**Response:** `201` `AuthResponseDto` (tokens scoped to new tenant) · `400`.

### POST `/api/tenants/switch/{tenantId}`
Switch the current user's active tenant. Verifies membership. Returns a fresh token pair scoped to the target tenant.
**Response:** `200` `AuthResponseDto` · `401` access denied.

---

## 6. Endpoints — Roles (`/api/roles`)

### POST `/api/roles`
Create an ASP.NET Identity role.
**Request** — `RoleCreateDto`: `{ "name": "Admin" }`
**Responses:** `200 { id, name }` · `409` exists · `400` identity error.

> ⚠️ This endpoint is **not currently protected by `[Authorize]`**. Lock it down before prod.

---

## 7. Endpoints — Instagram Webhook (`/api/webhooks/instagram`)

### GET `/api/webhooks/instagram`
Meta subscription verification. Reads `hub.mode`, `hub.verify_token`, `hub.challenge`. Returns the challenge as `text/plain` if `mode=subscribe` and verify token matches `Instagram:WebhookVerifyToken`. Else `403`.

### POST `/api/webhooks/instagram`
Inbound message ingestion.
1. Validates HMAC-SHA256 signature (`X-Hub-Signature-256` header) → `403` on mismatch.
2. Parses payload via `InstagramProvider.ParseWebhookPayload`.
3. For each message: looks up the channel **globally** (filter suppressed) by external account ID → runs `WebhookOrchestrator.HandleIncomingMessageAsync` under that tenant.
4. Always returns `200` (Meta requires response within 5s).

---

## 8. Endpoints — Mock Webhook (`/api/mock/webhook`)  *(dev tool)*

### POST `/api/mock/webhook/instagram`
Simulates an inbound Instagram DM without Meta verification. Hidden from OpenAPI (`[ApiExplorerSettings(IgnoreApi = true)]`).
**Request** — `MockIncomingMessageRequest`:
```jsonc
{
  "externalAccountId": "<ig-business-account-id>",
  "senderExternalId": "<ig-user-id>",
  "channelMessageId": null,        // null → auto-generated
  "senderUsername": "@john",
  "content": "عيزة البلوزة الزرقا",
  "threadId": "<optional>"
}
```
**Response:** `200 { processed: true, messageId: "..." }` · `404` no channel for that account.

> ⚠️ The dev-environment guard is currently commented out in the controller. Re-enable before production deployment.

### GET `/api/mock/webhook/env`
Returns `IWebHostEnvironment.EnvironmentName` — quick sanity check.

---

## 9. SignalR Hub — `/hubs/inbox`

- **Auth:** JWT bearer (same middleware as HTTP).
- **Groups:** client joins a tenant-scoped group on connect; only receives messages for their tenant.
- **Events (server → client):** `ReceiveMessage` returns the persisted `message`, a channel-enriched `conversation` summary, `totalUnreadCount`, and `channelUnreadCount`. `MessageStatusChanged` and `ConversationRead` also include `channelId`; read events carry both authoritative unread counts. See `M02_M03_FRONTEND_API.md` for the frozen TypeScript contract and examples.
- Triggered by `WebhookOrchestrator` after persisting an inbound message. Push failures are logged and swallowed (never break the 200 webhook response).

---

## 10. Planned Endpoints (not yet built)  🚧

These are needed to satisfy Phase 1 stories (see [IMPLEMENTATION_STATUS.md](./IMPLEMENTATION_STATUS.md)):

| Method/Route | Story |
|--------------|-------|
| `GET /api/conversations` (paginated, sorted) | M-02 |
| `GET /api/conversations/{id}/messages` | M-03 |
| `POST /api/conversations/{id}/messages` | M-03 |
| `POST /api/conversations/{id}/read` | M-02 |
| `GET/POST/PUT/DELETE /api/customers` (+ search) | M-07 |
| `GET/POST/PUT/DELETE /api/products` (+ variants, duplicate) | M-14 |
| `GET /api/orders/{id}` (+ status history) | M-10 |
| `POST /api/orders/{id}/status` | M-09 |
| `POST /api/orders/{id}/confirm` | M-11 |
| `GET /api/orders/export.csv` | M-08 |
| `GET /api/features` (+ admin toggle) | SYS-07 |
| `POST /api/channels/instagram/connect` (OAuth) | SYS-03 gap |
| `/admin/*` (settings, logs, usage) | AD-01..AD-05 |
