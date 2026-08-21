# TagerAI Project Context

> This is the day-to-day implementation compass for the backend repo. It reflects **what the code actually does today**, not just what the design docs intend. For full design detail see the authoritative source documents in `F:\iti\Graduation Project\`:
> - `TagerAI_Database_Schema.md` — PostgreSQL schema v1.0 (Operational Core)
> - `TagerAI_Implementation_Plan.md` — 36 user stories + 7 system stories, 3 phases
>
> When code and these docs disagree: **code wins for "what exists now," source docs win for "what should exist."**

---

## 1. What is TagerAI?

TagerAI is a **multi-tenant SaaS platform for social-media fashion sellers** (Egyptian market, Instagram-scoped for MVP). Merchants use it to manage customer conversations, orders, products, and customers in one place.

The product ships in three phases:

| Phase | Name | Rule |
|-------|------|------|
| **Phase 1** | Manual Core Platform | Functional end-to-end workflow **without AI**. Receive DMs, create orders, manage customers, export CSV. |
| **Phase 2** | AI Assistant | AI **suggests**; merchant always approves. NLP, extraction, reply suggestions, tagging, search, Kanban, dashboards. |
| **Phase 3** | AI Autonomous + Advanced | **Opt-in only** autonomous actions. Auto-confirm, proactive follow-ups, stock prediction, subscriptions. Default OFF. |

**Current state:** Mid-to-late Phase 1. Foundations (tenancy, auth, Instagram ingestion, realtime push) are in place; merchant-facing CRUD endpoints (customers, catalog, orders, CSV) are not yet built.

---

## 2. Stack (as actually implemented)

| Concern | Technology |
|---------|-----------|
| Runtime | .NET 10 (ASP.NET Core) |
| Orchestration | .NET Aspire (`TagerAI.API.AppHost` — PostgreSQL + pgAdmin + API) |
| Database | PostgreSQL via Npgsql |
| ORM | EF Core 10 + `EFCore.NamingConventions` (snake_case columns) |
| Auth | **ASP.NET Core Identity** (`ApplicationUser`, `IdentityRole<Guid>`) + JWT Bearer + refresh-token rotation |
| Realtime | SignalR hub at `/hubs/inbox` (tenant-scoped groups) |
| Validation | FluentValidation (auto-validation enabled) |
| API docs | OpenAPI + Scalar (dev only) |
| Logging | Serilog (console sink) |
| Rate limiting | Fixed-window per IP — auth endpoints: 5 req / 15 min |
| Channel | Instagram Graph API v19.0 (webhook ingestion + outbound `/me/messages`) |
| Response envelope | `GeneralResult<T>` everywhere |

---

## 3. Solution Layout

```
TagerAI-backend/
├── docs/                       ← this folder
├── TagerAI.API/                ← Presentation: controllers, hubs, middleware, Program.cs
├── TagerAI.BLL/                ← Business logic: services, DTOs, validators, channel providers
├── TagerAI.DAL/                ← Data access: DbContext, models, configs, repos, UoW, migrations, seed
├── TagerAI.Common/             ← Shared: constants, GeneralResult, ICurrentTenantAccessor
├── TagerAI.BLL.Tests/          ← xUnit tests
├── TagerAI.API.AppHost/        ← Aspire host (run this to start everything)
└── TagerAI.API.ServiceDefaults/← Aspire telemetry/health shared config
```

**Dependency flow is strictly unidirectional:** API → BLL → DAL → Common. Never add a reference that violates this order. See [ARCHITECTURE.md](./ARCHITECTURE.md).

---

## 4. Cross-Cutting Patterns You Must Follow

### 4.1 Multi-tenancy (most important)

- **Strategy:** Row-level isolation via `TenantId` on every tenant-scoped entity.
- **Enforcement:** `AppDbContext` auto-applies a global query filter to every entity implementing `ITenantScoped`:
  ```
  WHERE (IsTenantFilterSuppressed) OR (HasCurrentTenant AND entity.TenantId == CurrentTenantId)
  ```
- **Context source:** `ICurrentTenantAccessor` is populated by `CurrentTenantMiddleware` from JWT claims (`tenant_id`, `tenant_role`) on every request.
- **Safety:** When no tenant is in context **and** the filter is not suppressed, **zero tenant rows are returned**. This is by design — it prevents leaks.
- **Legitimate cross-tenant access:** Use `using var scope = _accessor.SuppressTenantFilter();` (e.g., webhook channel lookup by external ID).
- **Adding a tenant entity:** implement `ITenantScoped`, add `TenantId`. The filter applies automatically.

### 4.2 Response envelope

Every API response uses `GeneralResult<T>`:

```jsonc
// Success
{ "success": true, "data": { ... } }

// Failure
{ "success": false, "errors": [ { "type": "Conflict", "code": "Auth.Register.Email.AlreadyRegistered", "message": "..." } ] }
```

Error types: `Validation`, `Unauthorized`, `NotFound`, `Conflict`, `Failure`. Always use the `Errors.*` factory methods and the matching `ErrorCodes.*` constant — never inline magic strings.

### 4.3 Two-tier role model

- **Platform role** (`platform_role` claim): `Admin` (platform staff, no tenant) | `Merchant`. Stored in ASP.NET Identity roles. JWT `RoleClaimType` is configured to `"platform_role"`.
- **Tenant role** (`tenant_role` claim): `Owner` | `Agent` | `Viewer` — scoped to the active tenant. Comes from `tenant_memberships.role`.
- Helpers in `ClaimsPrincipalExtensions.cs`: `IsAdmin()`, `IsOwner()`, `IsAgentOrAbove()`, `HasTenantAccess()`, `GetTenantId()`, `GetTenantRole()`.

### 4.4 Persistence

- **Unit of Work** (`IUnitOfWork`) is the primary persistence surface used by BLL services. It aggregates all repositories + `SaveChangesAsync`.
- **Repositories:** generic `IGenericRepository<T>` plus specialized ones for channels, conversations, messages, customers, customer-channels, refresh tokens, memberships.
- **Timestamps** (`CreatedAt`/`UpdatedAt`) are set automatically by `AppDbContext.SaveChangesAsync`. Don't set them manually.
- **`CreatedAt` is immutable on update** — the change tracker marks it `IsModified = false`.
- **`ActivityLog` is append-only** — any modify/delete throws `InvalidOperationException`.

### 4.5 Entity configuration

- Configure entities via **Fluent API only** (configurations under `DAL/Data/Configurations/{Domain}/`). No data annotations on entities.
- Naming is auto snake_case via `EFCore.NamingConventions` — C# `ProductVariant` → table `product_variant_size_stocks`.

---

## 5. Phase 1 Implementation Status

Detailed per-story status lives in [IMPLEMENTATION_STATUS.md](./IMPLEMENTATION_STATUS.md). Summary:

| Story | Status | Notes |
|-------|--------|-------|
| **SYS-01** Multi-tenant DB | ✅ Done | All 20 domain entities + Identity tables, Fluent configs, migration `InitialCommit`, seed data, query filters, tenant interceptor. |
| **SYS-02** Auth & authorization | 🟡 Mostly done | JWT, refresh rotation w/ reuse detection, lockout, email confirmation, password reset, forgot-password. ⚠️ Uses Identity's default **PBKDF2**, not bcrypt (deviation from plan). |
| **SYS-03** Instagram + SignalR | 🟡 Partial | Webhook verification, HMAC-SHA256 validation, payload parsing, orchestrator (customer/conversation/message find-or-create), dedup, SignalR hub, outbound send w/ retry, token refresh. ❌ OAuth "Connect Instagram" flow not built. ❌ Token encryption-at-rest not implemented (TODO in code). |
| **SYS-05** CI/CD | ❌ Not started | No GitHub Actions / pipeline files found. |
| **SYS-07** Feature flags | 🟡 Partial | `tenant_features` table + default-seeding on registration exist. ❌ No middleware check, no `/features` endpoint, no admin toggle UI. |
| **M-01** Merchant registration | ✅ Done | Atomic create of user + tenant + membership + feature flags; email confirmation; rollback on failure. |
| **AD-01** Admin auth | 🟡 Partial | Role infra + `RolesController.Create` exist. ❌ No admin seeding via migration, no `/admin/*` isolation enforced. |
| **M-02 / M-03** Inbox & chat (backend) | 🟡 Backend ready | Persistence + realtime push work. ❌ No inbox-list / chat-history / send-message **API endpoints** yet. |
| **M-07** Customer profiles | ❌ Not started | Entity + repo exist; no controller/service/DTOs. |
| **M-14** Product catalog | ❌ Not started | Entity + config exist; no endpoints. |
| **M-10 / M-09 / M-11 / M-08** Orders + CSV | ❌ Not started | Entities + configs exist; no endpoints. |
| Phase 2 / Phase 3 | ❌ Not started | — |

---

## 6. Phase 1 Remaining Work (priority order)

1. **Customer profiles CRUD** (M-07) — list, search, detail, edit. Repo exists; add controller + service + DTOs.
2. **Product catalog** (M-14) — create/edit/variant/duplicate/soft-delete. Schema ready.
3. **Orders** — detail view (M-10), status state machine (M-09), confirmation send (M-11), CSV export (M-08). State machine must be enforced server-side with append-only `order_status_history`.
4. **Inbox/chat endpoints** (M-02/M-03) — `GET /api/conversations`, `GET /api/conversations/{id}/messages`, `POST /api/conversations/{id}/messages`. Backend plumbing is ready.
5. **Feature-flag middleware** (SYS-07) — check `tenant_features` before flagged behavior; add `/features` endpoint.
6. **OAuth Connect Instagram** (SYS-03 gap) — full merchant-side connect flow + token encryption at rest.
7. **CI/CD** (SYS-05) — GitHub Actions: PR test gate, dev auto-deploy, manual staging/prod gates.
8. **Admin auth hardening** (AD-01) — seed admin via migration, enforce `/admin/*` isolation.

---

## 7. Deviations & Open Decisions (Watch List)

These need explicit team decisions. The source docs and code disagree here.

| # | Topic | Source doc says | Code does | Resolution needed |
|---|-------|-----------------|-----------|-------------------|
| 1 | Password hashing | bcrypt, 12 rounds | ASP.NET Identity default (PBKDF2-SHA256) | Keep Identity default (acceptable, well-vetted) or swap to bcrypt? Recommend **keep PBKDF2** and update the plan. |
| 2 | Refresh-token lifetime | 30 days | 7 days (`RefreshTokenExpiryDays: 7` in appsettings) | Decide and align. |
| 3 | Access-token lifetime | 15 min | 15 min | ✅ Aligned. |
| 4 | Channel token storage | AES-256 encrypted at rest | Stored plaintext (TODO comment in `InstagramProvider`) | **Must implement** `ITokenEncryptionService` before prod. |
| 5 | Role names | Plan: `Owner/SupportAgent/SocialMediaManager` | Schema + code: `Owner/Agent/Viewer` | Schema/code wins. Update plan reference. |
| 6 | Admin isolation model | "separate admin flag or admin membership" | Admin = `platform_role=Admin` Identity role, no tenant | Works, but `/admin/*` routes are not yet isolated by policy. Add `[Authorize(Roles=Admin)]`. |
| 7 | Feature-flag keys | Plan: `ai_reply_suggestions, ai_order_extraction, ai_auto_confirm, kanban_view` | Code `FeatureKeys`: `ai_reply_suggestions, ai_order_extraction, ai_auto_send, ai_profile_building, ai_auto_tagging, kanban_board, csv_export` | Reconcile the list. `ai_auto_confirm` vs `ai_auto_send` — same concept? |
| 8 | `tenant_features` tenancy | "exception to tenant-scoped" but has `tenant_id` | Implemented as tenant-scoped (`ITenantScoped`? — verify) | Treat as tenant-scoped. |
| 9 | Slug uniqueness | Globally unique | Registration takes `dto.Slug` directly (no uniqueness check in service; enforced at DB level) | Add explicit conflict handling in `AuthService.RegisterAsync`. |
| 10 | Background jobs | Hangfire + Postgres (SYS-18, Phase 2) | Not present | Required before any Phase 2 AI work. |
| 11 | Migrations | "Don't reshape casually" | Single baseline `InitialCommit` | Additive migrations only from here. |

---

## 8. Hard Constraints (non-negotiable)

These come from the implementation plan acceptance criteria and must hold for any code touching these areas:

- **Registration is atomic.** User + tenant + membership + feature flags succeed together or roll back. (Implemented: `AuthService` rolls back the Identity user on failure.)
- **Login never reveals which field is wrong.** Generic "InvalidCredentials" for bad email or bad password. (Implemented.)
- **Forgot-password always returns 200.** Never reveal whether an email exists. (Implemented.)
- **Refresh-token reuse = revoke all sessions.** A revoked token presented again revokes every session for that user. (Implemented.)
- **Instagram webhooks verify HMAC-SHA256.** Invalid signature → 403. (Implemented in `HmacValidator` + `InstagramProvider.ValidateSignature`.)
- **Webhooks must respond 200 within 5 seconds.** Heavy work must be offloaded to background jobs (Phase 2). (Currently synchronous — acceptable while volume is low.)
- **SignalR clients join tenant-scoped groups only.** Never broadcast cross-tenant. (Implemented in `InboxHubGroups`.)
- **Orders are never deleted** — cancelled via `current_state = 'cancelled'` + `order_status_history` entry.
- **Order items use snapshot fields** (`product_name`, `variant_label`, `size_label`, `unit_price`) frozen at order time.
- **`order_status_history` is append-only.** Never update or delete.
- **AI features must be gated by `tenant_features`.** (Middleware not yet built — required before Phase 2.)
- **Autonomous AI actions require explicit opt-in + audit logs.** Default OFF. (Phase 3.)

---

## 9. Required Index Themes

Already designed in the schema; verify they're emitted by Fluent configs as you build the matching query paths:

- Every tenant-scoped table: index on `tenant_id`.
- Inbox sort: `conversations(tenant_id, status, last_message_at DESC)`.
- Chat history: `messages(conversation_id, created_at DESC)`.
- Webhook dedup: `messages(channel_message_id)`.
- Customer lookup: `customer_channels(tenant_id, channel_type, external_channel_id)`.
- Kanban: `orders(tenant_id, current_state)`.
- Order search: `orders(tenant_id, order_number)`.
- Notifications: `notifications(tenant_id, user_id, is_read)`.
- Feature flags: `tenant_features(tenant_id, feature_key)`.

---

## 10. Implementation Bias (how to write code here)

When building backend features, prefer:

- **Tenant-safe by default.** Repositories/services run under the current tenant filter. Suppress only with a scoped `using` and a comment explaining why.
- **Explicit transaction boundaries** for workflows creating multiple rows (registration already does this pattern).
- **Append-only history** for order state changes.
- **Snapshot data** for order line items.
- **Feature-flag checks** before AI or premium behavior.
- **Mockable external boundaries** for Instagram, email, AI providers, payment gateways (channel provider factory + `IEmailService` already follow this).
- **FluentValidation** for every request DTO; add the matching `ErrorCodes.*` for invalid-model responses in `Program.ResolveInvalidRequestCode`.
- **`GeneralResult<T>`** as the return type from services and the response body from controllers.

---

## 11. Where to Look Next

| Need | Doc |
|------|-----|
| Understand layers, dependency rules, request flow | [ARCHITECTURE.md](./ARCHITECTURE.md) |
| Per-story done/todo detail | [IMPLEMENTATION_STATUS.md](./IMPLEMENTATION_STATUS.md) |
| Endpoint list, auth, error format | [API_REFERENCE.md](./API_REFERENCE.md) |
| Run/test/deploy locally | [DEVELOPMENT.md](./DEVELOPMENT.md) |
| Naming/DTO/result/tenancy conventions | [CONVENTIONS.md](./CONVENTIONS.md) |
