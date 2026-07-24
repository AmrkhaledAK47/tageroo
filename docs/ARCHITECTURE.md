# Architecture

This document describes the structural architecture of the TagerAI backend: the layered design, dependency rules, cross-cutting concerns (multi-tenancy, authentication, realtime), and how requests flow end-to-end.

## 1. Solution Structure & Layered Architecture

The solution uses a **classic N-layer architecture** with strict unidirectional dependency flow. Each layer is a separate project.

```
TagerAI.API.AppHost            ← Aspire orchestrator (run this to start everything)
  └─ TagerAI.API               ← Presentation layer (controllers, hubs, middleware)
       └─ TagerAI.BLL          ← Business logic layer (services, DTOs, validators)
            └─ TagerAI.DAL     ← Data access layer (DbContext, models, repos, migrations)
                 └─ TagerAI.Common  ← Shared kernel (constants, results, tenancy)

TagerAI.API.ServiceDefaults    ← Aspire telemetry/health shared config (no business logic)
TagerAI.BLL.Tests              ← Unit tests for BLL
```

### Layer Responsibilities

| Layer | Owns | Does NOT do |
|-------|------|-------------|
| **API** (`TagerAI.API`) | HTTP, controllers, SignalR hubs, middleware pipeline, DI wiring (`Program.cs`), HMAC validation, rate limiting | Business logic, direct DB access |
| **BLL** (`TagerAI.BLL`) | Services that orchestrate business workflows, DTOs, FluentValidation validators, external channel providers (Instagram), email | HTTP concerns, EF Core `DbContext` configuration |
| **DAL** (`TagerAI.DAL`) | `AppDbContext`, entity models, Fluent API configurations, repositories, Unit of Work, migrations, seed data, tenant interceptor | Business rules, HTTP |
| **Common** (`TagerAI.Common`) | Constants (`PlatformRoles`, `TenantRoles`, `ErrorCodes`), `GeneralResult` envelope, `ICurrentTenantAccessor` | Anything that depends on a specific layer |

### Dependency Rule (critical)

> **Dependencies flow inward only.** `Common` depends on nothing. `DAL` depends only on `Common`. `BLL` depends on `DAL` + `Common`. `API` depends on `BLL` + (Aspire service defaults).
>
> Never add a project reference that violates this order. If `Common` needs to know about an entity, the abstraction is leaking — reconsider.

## 2. Presentation Layer (API)

### Entry Point — `Program.cs`

`TagerAI.API/Program.cs` is the composition root. The middleware pipeline runs in this exact order (order matters):

```
1. Serilog host (logging)
2. AddServiceDefaults()           ← Aspire telemetry + health
3. AddDAL / AddApiIdentity / AddBLL / AddSignalR
4. JwtBearer authentication       ← RoleClaimType = "platform_role"
5. RateLimiter ("auth-ip-limit")  ← 5 req / 15 min per IP on auth endpoints
6. Authorization
7. HmacValidator
8. Controllers + FluentValidation auto-validation
9. ApiBehaviorOptions             ← Standardized 400 error envelope
10. OpenAPI + Scalar (dev only)
11. CORS ("AllowAngular" → localhost:4200)
```

Request pipeline (`app.Build()` onward):

```
MapDefaultEndpoints()             ← Aspire health
UseExceptionHandlingMiddleware()
[Dev] MapOpenApi / MapScalarApiReference
UseHttpsRedirection()
UseCors("AllowAngular")
UseAuthentication()
UseCurrentTenant()                ← sets tenant context from JWT claims
UseAuthorization()
Database.Migrate()                ← auto-apply migrations on startup
SeedDataProvider.SeedAsync()
MapControllers()
MapHub<InboxHub>("/hubs/inbox")
```

> **Note:** `Database.Migrate()` and `SeedAsync()` run on every startup. This is intentional for dev. In production, consider gating seeding behind an explicit flag.

### Controllers

All controllers live under `TagerAI.API/Controllers/` and use `[ApiController]` + a route prefix. Current controllers:

| Controller | Route | Purpose |
|-----------|-------|---------|
| `AuthController` | `/api/auth` | Register, login, refresh, logout, forgot/reset password, confirm email. Rate-limited. |
| `TenantController` | (under `Controllers/Tenant/`) | Tenant summary / management. |
| `RoleController` | (under `Controllers/Roles/`) | Role listing/creation. |
| `InstagramWebhookController` | `/api/webhooks/instagram` | Instagram webhook verification (GET) + message ingestion (POST). |
| `MockWebhookController` | (dev only) | Simulates Instagram DM events for local testing without Meta approval. |

### Middleware

| Middleware | File | Responsibility |
|-----------|------|----------------|
| `CurrentTenantMiddleware` | `Middleware/CurrentTenantMiddleware.cs` | Reads `tenant_id`, `tenant_role`, user id from JWT claims and populates `ICurrentTenantAccessor`. This is what activates the tenant query filter. |
| `ExceptionHandlingMiddleware` | `Middleware/ExceptionHandlingMiddleware.cs` | Catches unhandled exceptions and returns a standardized `GeneralResult` error envelope. |

### SignalR Hubs

- **`InboxHub`** at `/hubs/inbox` — pushes new incoming messages to connected merchant clients in real time.
- `InboxHubGroups` — manages tenant-scoped group membership (clients join a group keyed by `tenantId` so messages never leak cross-tenant).
- `IInboxHubService` / `InboxHubService` — abstraction used by the BLL (`WebhookOrchestrator`) to push notifications without depending directly on SignalR internals. `NoOpInboxHubService` is a no-op fallback.

> **Future:** Redis backplane is required once the backend runs > 1 instance. Single-instance dev uses the in-memory backplane.

## 3. Business Logic Layer (BLL)

### Service Registration

All BLL services are registered via `TagerAI.BLL/ServiceExtension/ServiceExtension.cs` → `AddBLL(IConfiguration)`:

```csharp
services.AddScoped<ITokenService, TokenService>();
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<IEmailService, EmailService>();
services.AddHttpClient<InstagramProvider>();
services.AddScoped<IChannelProvider>(sp => sp.GetRequiredService<InstagramProvider>());
services.AddScoped<IChannelProviderFactory, ChannelProviderFactory>();
services.AddScoped<ICustomerResolver, CustomerResolver>();
services.AddScoped<IConversationService, ConversationService>();
services.AddScoped<IMessageService, MessageService>();
services.AddScoped<IWebhookOrchestrator, WebhookOrchestrator>();
services.AddScoped<ITenantService, TenantService>();
services.AddValidatorsFromAssemblyContaining<RegisterDTOValidator>();
```

### Key Services

| Service | Responsibility |
|---------|---------------|
| `AuthService` | Registration (creates tenant + owner + memberships + feature flags atomically), login, refresh token rotation with reuse detection, logout, password reset, email confirmation. |
| `TokenService` | Generates JWT access tokens with `platform_role`, `tenant_id`, `tenant_role` claims. Supports tenant override (for switch-tenant). |
| `TenantService` | Tenant summaries / management. |
| `EmailService` | Sends confirmation + reset emails (SMTP settings in config). |
| `WebhookOrchestrator` | Coordinates the full inbound message flow: resolve channel → resolve customer → resolve conversation → persist message → push SignalR. |
| `CustomerResolver` | Find-or-create customer from an incoming message's external channel identity. |
| `ConversationService` | Find-or-create conversation for a customer on a channel. |
| `MessageService` | Persist message with dedup via `channel_message_id`. |
| `InstagramProvider` | Instagram Graph API client: HMAC signature validation, payload parsing, outbound send with retry, token refresh. |
| `ChannelProviderFactory` | Resolves the correct `IChannelProvider` by channel type (extensible for WhatsApp/Facebook later). |

### External Provider Abstraction

Channels are abstracted behind `IChannelProvider` + `IChannelProviderFactory`. Today only `InstagramProvider` exists, but the factory pattern is in place so WhatsApp / Facebook Messenger can be added without touching the orchestrator.

### Validation

FluentValidation is used for all request DTOs. Validators live in `TagerAI.BLL/Validators/` and are auto-registered. Auto-validation is enabled, so invalid requests short-circuit into the standard `GeneralResult` 400 envelope before reaching controller bodies.

## 4. Data Access Layer (DAL)

### DbContext — `AppDbContext`

`TagerAI.DAL/Data/Context/AppDbContext.cs` extends `IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>`.

**Key behaviors:**

- **Tenant query filter (automatic):** In `OnModelCreating`, every entity implementing `ITenantScoped` gets a global query filter:
  ```
  WHERE (IsTenantFilterSuppressed) OR (HasCurrentTenant AND entity.TenantId == CurrentTenantId)
  ```
  This means tenant-scoped queries automatically filter to the current tenant unless the filter is explicitly suppressed.
- **Timestamps (automatic):** `SaveChangesAsync` overrides set `CreatedAt` (on add) and `UpdatedAt` (on every change). `CreatedAt` is marked `IsModified = false` on updates to prevent overwrites.
- **ActivityLog append-only enforcement:** Any `Modified` or `Deleted` state on `ActivityLog` throws `InvalidOperationException`. Logs are immutable.
- **Configurations:** All Fluent API configurations are auto-discovered via `ApplyConfigurationsFromAssembly`.

### Tenant Context — `ICurrentTenantAccessor`

The single source of truth for "which tenant is this request running as?" Lives in `TagerAI.Common/Tenancy/`.

- `SetTenant(tenantId, userId, role)` — populate from JWT claims in `CurrentTenantMiddleware`.
- `SuppressTenantFilter()` — returns `IDisposable`; use in a `using` block for cross-tenant queries (e.g., webhook lookup before tenant context is known).
- `UseTenant(...)` / `UseUser(...)` — scoped overrides with automatic restore on dispose.

> **Rule:** Never set `CurrentTenantAccessor` state directly in a service. Always go through the middleware or use the scoped `using` helpers. For background jobs (Phase 2+), the job runner is responsible for setting the tenant context before executing work.

### Repository Pattern + Unit of Work

- **`IGenericRepository<T>`** — `GetByIdAsync`, `GetAllAsync`, `AddAsync`, `Update`, `Delete`.
- **Specialized repositories** extend the generic one with entity-specific queries:
  - `IChannelRepository` — `GetByExternalAccountAsync`, `GetByExternalAccountIdGloballyAsync` (suppressed filter).
  - `IConversationRepository`, `IMessageRepository`, `ICustomerRepository`, `ICustomerChannelRepository`.
  - `IRefreshTokenRepository` — `FindByTokenAsync`, `RevokeAllForUserAsync` (token rotation + reuse detection).
  - `IMembershipRepository` — `GetActiveMembershipAsync(userId)` and `(userId, tenantId)` overload.
- **`IUnitOfWork`** — aggregates all repositories + exposes `SaveChangesAsync`. This is the primary persistence surface used by BLL services.

### Entity Organization

Entities are grouped by domain under `TagerAI.DAL/Data/Models/`:

```
Models/
├── Shared/      ← interfaces: ITenantScoped, IHasTimestamps, IAuditableEntity, ISoftDeletable
├── Tenancy/     ← Tenant, TenantMembership, TenantFeature (+ Enums: FeatureKeys, MembershipStatuses, TenantStatuses)
├── Auth/        ← ApplicationUser, RefreshToken
├── Audit/       ← ActivityLog
├── CRM/         ← Customer, CustomerChannel, CustomerTag, CustomerTagRelation
├── Catalog/     ← Category, Product, ProductVariant, ProductVariantSizeStock
├── Messaging/   ← Channel, Conversation, Message, Attachment, ConversationTag(+Relation) (+ 6 Enums)
├── Orders/      ← Order, OrderItem, OrderStatusHistory (+ Enums)
└── Notifications/ ← Notification (+ Enums)
```

Each entity has a matching Fluent API configuration under `Data/Configurations/{Domain}/`. **Always configure entities via Fluent API, not data annotations** — this is the project convention.

### Naming Conventions

`EFCore.NamingConventions` is configured (`UseSnakeCaseNamingConvention()`) so all tables and columns are generated in snake_case regardless of the C# property name. Example: `ProductVariantSizeStock` → table `product_variant_size_stocks`, property `CreatedAt` → column `created_at`.

### Migrations & Seed Data

- **Migrations:** `TagerAI.DAL/Migrations/` — currently one baseline migration `20260705234502_InitialCommit`. Auto-applied on startup via `Database.Migrate()`.
- **Seed data:** `TagerAI.DAL/Data/SeedData/` contains deterministic seed classes (using `DeterministicGuid` for stable IDs across runs). `SeedDataProvider.SeedAsync()` orchestrates seeding on startup. Seeds cover all major tables — useful for local dev and integration tests.

## 5. Common Layer

| File | Purpose |
|------|---------|
| `Constants/PlatformRoles.cs` | `Admin`, `Merchant` (platform-level role claim). |
| `Constants/TenantRoles.cs` | `Owner`, `Agent`, `Viewer` (per-tenant role claim). |
| `Constants/ErrorCodes.cs` | Hierarchical string constants for every error path (`Auth.Register.Email.AlreadyRegistered`, etc.). |
| `GeneralResult/GeneralResult.cs` | The standard API response envelope. `GeneralResult<T>.Ok(data)` / `.Fail(errors)`. |
| `GeneralResult/Errors.cs` | Error factories: `Validation`, `Unauthorized`, `NotFound`, `Conflict`, `Failure` — each produces an error with a `Type` and `Code`. |
| `Tenancy/ICurrentTenantAccessor.cs` + `CurrentTenantAccessor.cs` | Scoped tenant context state. |

## 6. Cross-Cutting Concerns

### 6.1 Authentication & Authorization

**Auth flow:**

1. User registers → `AuthService.RegisterAsync` creates `ApplicationUser` (ASP.NET Core Identity), assigns `Merchant` platform role, creates `Tenant` + `TenantMembership` (role `Owner`) + seeds `TenantFeature` rows — **all atomically** with rollback on failure.
2. Email confirmation token generated and sent (Base64Url encoded). Login is blocked until email is confirmed.
3. Login validates credentials, checks lockout, checks email confirmed, issues:
   - **Access token** (JWT, 15-min expiry, claims: `NameIdentifier`, `Email`, `Name`, `Jti`, `platform_role`, `tenant_id`, `tenant_role`).
   - **Refresh token** (random, **SHA-256 hashed before DB storage**, 7-day expiry, rotation on use).
4. Refresh detects **token reuse** (using a revoked token) → revokes all sessions for the user.
5. JWT `RoleClaimType` is configured as `"platform_role"`. Tenant role is carried in a separate `"tenant_role"` claim.

**Two-tier role model:**

- **Platform roles** (`platform_role` claim): `Admin` (platform staff, no tenant) vs `Merchant`.
- **Tenant roles** (`tenant_role` claim): `Owner`, `Agent`, `Viewer` — scoped to the active tenant.

Helper extensions in `ClaimsPrincipalExtensions.cs`: `IsAdmin()`, `IsOwner()`, `IsAgentOrAbove()`, `HasTenantAccess()`, `GetTenantId()`, `GetTenantRole()`.

### 6.2 Multi-Tenancy

This is the most important cross-cutting concern. **Read this twice.**

- **Strategy:** Row-level isolation via `tenant_id` column on every tenant-scoped table.
- **Enforcement:** EF Core global query filter applied automatically to all `ITenantScoped` entities (see `AppDbContext.ApplyTenantQueryFilters`).
- **Context source:** `ICurrentTenantAccessor` is populated by `CurrentTenantMiddleware` from JWT claims on every HTTP request.
- **Safety:** When `HasCurrentTenant == false` and the filter is not suppressed, **no tenant rows are returned** (the filter evaluates to `false AND ...`). This prevents accidental cross-tenant leaks.
- **Suppression:** Use `using var scope = accessor.SuppressTenantFilter()` for legitimate cross-tenant queries (e.g., webhook channel lookup which must find the channel by external ID across all tenants).
- **Write side:** `TenantConnectionInterceptor` (`Data/Tenancy/TenantConnectionInterceptor.cs`) helps enforce tenant context on connection/save.

> **When adding a new entity:** If it belongs to a tenant, implement `ITenantScoped` and add `TenantId`. The query filter is applied automatically. Never write a tenant-scoped query without the filter active.

### 6.3 Realtime (SignalR)

- Hub: `InboxHub` at `/hubs/inbox`.
- Grouping: clients join a group keyed by `tenantId` → messages broadcast only within the tenant.
- Auth: reuses the same JWT middleware (no separate auth).
- Trigger: `WebhookOrchestrator` calls `IInboxHubService.SendNewMessageAsync` after persisting an incoming message. Failures are logged and swallowed (never break the webhook 200 response).

### 6.4 Instagram Integration

Inbound (webhook):

1. `InstagramWebhookController.Verify` (GET) handles Meta's subscription verification (`hub.mode=subscribe`, `hub.verify_token`, echoes `hub.challenge`).
2. `InstagramWebhookController.Receive` (POST) validates HMAC-SHA256 signature via `HmacValidator`, then parses via `InstagramProvider.ParseWebhookPayload`, then dispatches each message through `WebhookOrchestrator`.
3. Channel is looked up **globally** (filter suppressed) by external account ID to find the owning tenant.
4. Customer + conversation resolved find-or-create, message persisted with dedup via `channel_message_id`.
5. Webhook returns `200 OK` within the 5-second Meta requirement.

Outbound (send):

- `InstagramProvider.SendMessageAsync` posts to `/me/messages` with retry on 429 (exponential backoff: 1s → 2s → 4s).

Token refresh:

- `RefreshAccessTokenAsync` calls Instagram's `/refresh_access_token` endpoint.
- ⚠️ **TODO (in code):** tokens are not yet encrypted at rest. An `ITokenEncryptionService` is planned. Per the schema, `access_token` and `refresh_token` must be AES-256 encrypted.

### 6.5 Error Handling & Response Envelope

Every API response uses `GeneralResult<T>`:

```jsonc
// Success
{ "success": true, "data": { ... } }

// Failure
{ "success": false, "errors": [ { "type": "Conflict", "code": "Auth.Register.Email.AlreadyRegistered", "message": "..." } ] }
```

- `ExceptionHandlingMiddleware` wraps unhandled exceptions into this envelope.
- `ApiBehaviorOptions.InvalidModelStateResponseFactory` wraps model-binding / FluentValidation failures into the same envelope with context-specific error codes (`Program.ResolveInvalidRequestCode`).
- Rate-limit rejections (`429`) also use the envelope.

## 7. Request Flow Examples

### 7.1 Merchant Login

```
Client POST /api/auth/login
  → AuthController.Login
  → AuthService.LoginAsync
      → UserManager.FindByEmailAsync
      → check lockout, email confirmed, password
      → reset access failed count
      → TokenService.GenerateAccessTokenAsync (JWT with tenant_id claim)
      → create + hash refresh token, persist
  → return GeneralResult<AuthResponseDto>
```

### 7.2 Incoming Instagram DM

```
Meta POST /api/webhooks/instagram
  → InstagramWebhookController.Receive
  → HmacValidator.ValidateAsync (HMAC-SHA256)
  → InstagramProvider.ParseWebhookPayload
  → for each message:
      → ChannelRepository.GetByExternalAccountIdGloballyAsync (filter suppressed)
      → WebhookOrchestrator.HandleIncomingMessageAsync(tenantId, dto)
          → set tenant context on accessor
          → CustomerResolver.ResolveAsync (find-or-create)
          → ConversationService.ResolveAsync (find-or-create)
          → MessageService.PersistAsync (dedup by channel_message_id)
          → UnitOfWork.SaveChangesAsync
          → InboxHubService.SendNewMessageAsync (realtime push)
  → return 200 OK
```

### 7.3 Tenant-Scoped Read (e.g., customer list)

```
Client GET /api/customers (with JWT)
  → Auth middleware (validate JWT)
  → CurrentTenantMiddleware (populate ICurrentTenantAccessor from claims)
  → Authorization
  → Controller action
  → Service → UnitOfWork.Customers (GenericRepository<Customer>)
  → EF Core query with automatic tenant filter active
  → only current tenant's customers returned
```

## 8. Aspire Orchestration

`TagerAI.API.AppHost/AppHost.cs` defines the local dev topology:

- **PostgreSQL** resource (+ pgAdmin) using `pgvector/pgvector:pg17`.
- **Redis** resource used by the AI conversation/session cache.
- **Mailpit** for local email capture.
- **TagerAI.API** wired to the named database, Redis, and Mailpit through service discovery.

`TagerAI.API.ServiceDefaults/Extensions.cs` adds the standard Aspire service defaults (OpenTelemetry tracing/metrics/logging, health checks, resiliency) shared across services.

The API also hosts Agent Framework DevUI at `/devui` in local AppHost run mode.
There is no separate DevHost process. The committed dev-tools switch is disabled,
and AppHost enables it only for local runs.

To run locally: launch the `TagerAI.API.AppHost` project (not the API directly).
This spins up pgvector PostgreSQL, Redis, Mailpit, the API, and the Aspire dashboard.
