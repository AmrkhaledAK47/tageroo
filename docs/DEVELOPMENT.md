# Development

How to set up, run, test, and develop against the TagerAI backend locally.

---

## 1. Prerequisites

| Tool | Version | Notes |
|------|---------|-------|
| .NET SDK | **10.x** | Project targets `net10.0`. |
| IDE | VS 2026 / Rider / VS Code | C# Dev Kit recommended. |
| Docker Desktop | latest | Required by Aspire for the PostgreSQL container. |
| Aspire workload | `aspire` | `dotnet workload update` then `dotnet workload install aspire`. |
| (Optional) pgAdmin | — | Aspire launches it for you. |
| Git | latest | |

---

## 2. First-Time Setup

```bash
# 1. Clone
git clone <repo-url> TagerAI-backend
cd TagerAI-backend
git checkout dev

# 3. Restore
dotnet restore TagerAI.API.slnx

# 4. Trust the dev HTTPS cert (one-time)
dotnet dev-certs https --trust
```

### Configuration

All local config lives in `TagerAI.API/appsettings.json`. **Do not commit production secrets.** Override locally via User Secrets or environment variables:

```bash
cd TagerAI.API
dotnet user-secrets init
dotnet user-secrets set "JwtSettings:SecretKey" "<32+ random chars>"
dotnet user-secrets set "Instagram:AppSecret" "<your-meta-app-secret>"
dotnet user-secrets set "Instagram:WebhookVerifyToken" "<your-verify-token>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=6666;Database=TagerAI;Username=postgres;Password=postgres"
```

Key settings (see `appsettings.json`):

| Key | Purpose | Dev default |
|-----|---------|-------------|
| `ConnectionStrings:DefaultConnection` | Postgres conn string | localhost:5432 (Aspire exposes 6666 — see below) |
| `JwtSettings:SecretKey` | JWT signing key (≥32 chars) | dev placeholder |
| `JwtSettings:AccessTokenExpiryMinutes` | access token TTL | 15 |
| `JwtSettings:RefreshTokenExpiryDays` | refresh token TTL | 7 |
| `AiProvider:NetworkTimeoutSeconds` | Maximum duration of one Azure OpenAI network operation | 300 |
| `Instagram:AppId` / `AppSecret` | Meta app creds | dev placeholder |
| `Instagram:GraphApiBaseUrl` | Versioned Instagram Graph API base for account and messaging calls | `https://graph.instagram.com/v25.0` |
| `Instagram:LongLivedTokenUrl` | Dedicated, unversioned short-to-long-lived token exchange endpoint | `https://graph.instagram.com/access_token` |
| `Instagram:WebhookVerifyToken` | Meta webhook verify token | `1234` (change!) |
| `EmailSettings:*` | SMTP (dev: localhost:1025, e.g. MailHog/Papercut) | — |
| `FrontendBaseUrl` / `ApiBaseUrl` | link generation in emails | localhost:3000 / 5000 |

> ⚠️ The committed `appsettings.json` contains **dev-only placeholder secrets** (`AppSecret`, `SecretKey`). They must be overridden for any non-local environment.

---

## 3. Running the App

### Option A — Aspire AppHost (recommended)

Launches pgvector PostgreSQL (+ pgAdmin), Redis, Mailpit, the API, and the Aspire
dashboard together with service discovery.

```bash
# From repo root
dotnet tool restore
dotnet run --project TagerAI.API.AppHost
```

- The Aspire dashboard URL is printed in the console.
- The API uses a dynamic endpoint shown in the Aspire dashboard.
- Agent Framework DevUI is available at the API endpoint plus `/devui`.
- AppHost sets `DevTools:Enabled=true` only for local run mode.
- PostgreSQL and Redis use dynamic local ports. Aspire injects both connection
  strings into the API, so no local ports belong in tracked settings.
- pgAdmin and Mailpit appear in the Aspire resource list.

#### Agent DevUI

1. Start `TagerAI.API.AppHost`.
2. Open the `tagerai-api` endpoint shown by Aspire.
3. Append `/devui`.
4. Select `orchestrator`, `order-agent`, or `customer-reply-agent`.
5. Ask the agent to call `load_replay_transcript` with
   `order-classification`, `order-handling`, or `customer-reply`.

The fixtures are synthetic and embedded in the API. DevUI shares the local Redis
session cache with the API and never calls the Instagram webhook.

Long-running agent responses use the AI-specific
`AiProvider:NetworkTimeoutSeconds` setting. The default is five minutes, and
startup validation accepts values from 30 through 900 seconds. This setting is
applied to the Azure OpenAI SDK only; it does not weaken timeout policies for
ordinary API HTTP clients. Requests remain cancellable when the caller
disconnects.

### Option B — API directly (you bring your own dependencies)

```bash
# Configure PostgreSQL and optionally Redis in User Secrets first
dotnet run --project TagerAI.API

# Or launch isolated agent tooling without migrations or seeding
dotnet run --project TagerAI.API --launch-profile devui
```

Without `ConnectionStrings:session-cache`, the API uses an in-memory distributed
cache for direct development. DevUI remains disabled unless both Development and
`DevTools:Enabled=true` are explicitly configured. The `devui` profile also
disables database delivery workers, migrations, and seeding so it can run as an
isolated agent workbench.

---

## 4. EF Core Migrations

Migrations live in `TagerAI.DAL/Migrations/`. Tooling:

```bash
# Install the dotnet-ef tool once
dotnet tool install --global dotnet-ef

# Add a migration (run from repo root)
dotnet ef migrations add <Name> \
  --project TagerAI.DAL \
  --startup-project TagerAI.API

# Update DB manually (optional — the app auto-migrates on startup)
dotnet ef database update \
  --project TagerAI.DAL \
  --startup-project TagerAI.API

# Generate SQL script instead (for reviewing/DBA review)
dotnet ef migrations script \
  --project TagerAI.DAL \
  --startup-project TagerAI.API
```

**Rules:**
- **Never edit an existing migration.** The baseline is `20260705234502_InitialCommit`; add new migrations on top.
- Prefer additive changes (add columns/tables) over destructive ones.
- Configure entities via Fluent API in `DAL/Data/Configurations/{Domain}/`, not data annotations.

### Seed data
`TagerAI.DAL/Data/SeedData/*` contains deterministic seeders (using `DeterministicGuid`). `SeedDataProvider.SeedAsync(app.Services)` is invoked from `Program.cs`. To add seed data: create a new `*Seed.cs`, call it from `SeedDataProvider`, and use `DeterministicGuid` for stable IDs.

---

## 5. Testing Instagram Webhooks Locally

Meta webhooks require a public HTTPS URL. For local dev you have two options:

### Option A — Mock webhook controller (no Meta needed)
The easiest path. POST to `POST /api/mock/webhook/instagram` with a `MockIncomingMessageRequest` body (see [API_REFERENCE.md §8](./API_REFERENCE.md)). It bypasses HMAC and runs the full orchestrator pipeline.

> ⚠️ The dev-only guard on `MockWebhookController` is currently commented out. Re-enable it before deploying anywhere non-local.

### Option B — Real Meta webhooks via ngrok
1. Complete Meta Business Verification + approve `instagram_manage_messages` / `pages_messaging` permissions (3–10 day lead time — start early).
2. Expose local API: `ngrok http https://localhost:5000`.
3. In your Meta App dashboard, set the webhook callback URL to the ngrok URL + `/api/webhooks/instagram`, and the verify token to `Instagram:WebhookVerifyToken`.
4. Subscribe to the relevant Instagram message fields.

---

## 6. Building & Testing

```bash
# Build whole solution
dotnet build TagerAI.API.slnx

# Run all unit and integration tests
dotnet test TagerAI.API.slnx

# Watch run for hot reload during dev
dotnet watch run --project TagerAI.API.AppHost
```

The test project currently contains FluentValidation tests for `RegisterDTOValidator`. As features land, add tests for:
- Tenant isolation (cross-tenant queries return nothing).
- Auth flows (login, refresh rotation, reuse detection, lockout).
- Webhook HMAC validation (valid/invalid signatures).
- Order state-machine transitions (valid + invalid).

---

## 7. Debugging Tips

- **Serilog console** is the primary log sink; check the Aspire dashboard for structured logs/traces.
- **Tenant filter surprises?** If queries unexpectedly return nothing, check `ICurrentTenantAccessor` — the `CurrentTenantMiddleware` runs after auth. For background jobs you must set the tenant context yourself. Use `SuppressTenantFilter()` only with a comment.
- **Migration mismatch errors?** Delete the Aspire Postgres data volume only as a last resort (`docker volume rm tagerai-postgres-data`); otherwise let `Database.Migrate()` apply incremental migrations.
- **"Channel not found" in mock webhook?** Your `externalAccountId` must match a `channels.external_account_id` row (seed data or a real connected channel).
- **Email not arriving?** `EmailSettings` defaults to `localhost:1025` — run MailHog/Papercut locally to capture mail.

---

## 8. Git Workflow

- `main` → production. PRs merge here.
- `dev` → active development branch.
- Feature branches: `feature/<short-description>` or `feat/<story-id>` (e.g. `feat/m-07-customers`).
- Commit messages follow conventional commits (recent history uses `feat:`, `fix:`, `chore:`).
- **Do not commit secrets.** Use User Secrets locally; GitHub Secrets / AWS Secrets Manager for deployed environments.

> CI/CD (SYS-05) is **not yet set up**. There is no GitHub Actions workflow, Dockerfile, or deploy script. Building this is a Phase 1 story.

---

## 9. Common Tasks

### "Add a new tenant-scoped entity"
1. Create model in `DAL/Data/Models/<Domain>/`, implement `ITenantScoped` (+ `IHasTimestamps`, `ISoftDeletable`, `IAuditableEntity` as needed).
2. Add Fluent API config in `DAL/Data/Configurations/<Domain>/<Entity>Configuration.cs`.
3. Register `DbSet<<Entity>>` in `AppDbContext`.
4. Add `IGenericRepository<<Entity>>` to `IUnitOfWork` + `UnitOfWork` (or a specialized repo + interface in `DAL/Repositories/`).
5. `dotnet ef migrations add <Name> --project TagerAI.DAL --startup-project TagerAI.API`.
6. Add DTOs + validator in BLL, service method, controller endpoint. Wrap results in `GeneralResult<T>`.

### "Add a new API endpoint"
1. DTO (request) + FluentValidation validator in `TagerAI.BLL/DTOs/`.
2. Service method on the relevant `I*Service` (return `GeneralResult<T>`).
3. Controller action with `[ProducesResponseType]` attributes; map `GeneralResult` to HTTP status (Conflict → 409, NotFound → 404, etc.).
4. If new validation codes are needed, add them to `Common/Constants/ErrorCodes.cs` and route them in `Program.ResolveInvalidRequestCode`.

### "Add a new channel provider (WhatsApp etc.)"
1. Implement `IChannelProvider` (ChannelType, ValidateSignature, ParseWebhookPayload, SendMessageAsync, RefreshAccessTokenAsync).
2. Register it in `AddBLL` (`services.AddScoped<IChannelProvider, YourProvider>()`).
3. The `ChannelProviderFactory` picks it up automatically by `ChannelType`.

---

## 10. Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| Build fails on `net10.0` | Wrong SDK | Install .NET 10 SDK |
| Aspire won't start Postgres | Docker not running | Start Docker Desktop |
| 401 on every protected call | JWT `SecretKey` mismatch between token issue + validate | Ensure same `JwtSettings:SecretKey` |
| Webhook returns 403 | HMAC signature mismatch | Verify `Instagram:AppSecret` matches Meta app |
| Empty query results (tenant filter) | No tenant in context | Confirm `tenant_id` claim in JWT; check middleware order |
| Migration `PendingModelChangesWarning` | Model + migrations out of sync | Add a migration capturing the change |
