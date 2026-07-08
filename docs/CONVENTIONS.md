# Conventions

The patterns the existing code follows. Match these when adding code so the codebase stays consistent. This is the "how we write code here" reference.

---

## 1. Project & Namespace Rules

- **Four functional projects** with strict unidirectional dependencies:
  ```
  API → BLL → DAL → Common
  ```
  Never add a reference that violates this order.
- **Namespaces** follow folder structure inside each project:
  - `TagerAI.DAL.Data.Models.<Domain>` (e.g. `TagerAI.DAL.Data.Models.CRM`)
  - `TagerAI.DAL.Data.Configurations.<Domain>`
  - `TagerAI.DAL.Repositories.<Area>`
  - `TagerAI.BLL.Services.<Area>`
  - `TagerAI.BLL.DTOs.<Area>.<Feature>`
  - `TagerAI.API.Controllers.<Area>` (or root `TagerAI.API.Controllers`)
- **Aspire projects** (`TagerAI.API.AppHost`, `TagerAI.API.ServiceDefaults`) are infrastructure only — no business logic.

---

## 2. Naming

| Element | Convention | Example |
|---------|-----------|---------|
| Classes / methods / properties | PascalCase | `CustomerResolver`, `ResolveAsync` |
| Local vars / parameters | camelCase | `tenantId`, `dto` |
| Private fields | `_camelCase` | `_unitOfWork` |
| Interfaces | `I` prefix | `ICustomerResolver` |
| Constants | PascalCase (C#) / snake_case (DB) | `FeatureKeys.AiReplySuggestions` → `ai_reply_suggestions` |
| DB tables/columns | snake_case (auto via `EFCore.NamingConventions`) | `product_variant_size_stocks`, `created_at` |
| DTOs | suffix `Dto` / `DTO` (both exist — prefer `Dto` for new) | `RegisterRequestDto` |
| Validators | suffix `Validator` | `RegisterDTOValidator` |
| Repositories | suffix `Repository` + matching `I` | `CustomerRepository` / `ICustomerRepository` |
| Configurations | suffix `Configuration` | `CustomerConfiguration` |
| Enums | plural/plural-concept PascalCase | `OrderStates`, `ChannelTypes` |

---

## 3. DTOs (Data Transfer Objects)

- DTOs live in `TagerAI.BLL/DTOs/<Area>/<Feature>/`.
- **Request DTOs** use `required` + data annotations for simple rules; complex rules go in a FluentValidation validator.
  ```csharp
  public class RegisterRequestDto
  {
      [Required, MinLength(2)]
      public required string Name { get; set; }

      [Required, MinLength(2), MaxLength(100)]
      [RegularExpression("^[a-z0-9-]+$", ErrorMessage = "...")]
      public required string Slug { get; set; }
  }
  ```
- **Response DTOs** are plain POCOs; return them inside `GeneralResult<T>`.
- DTOs map to entities inside the service layer — **never expose entities directly to/from controllers.**

---

## 4. Validation

- Use **FluentValidation** for every request DTO. Validators live in `TagerAI.BLL/Validators/<Area>/`.
- Auto-validation is enabled — invalid requests short-circuit before the controller action runs, producing a `400` with the standard `GeneralResult<bool>` error envelope.
- For each new endpoint that has its own validation code path, add an entry to `Program.ResolveInvalidRequestCode` so model-state failures get a specific error code.
- Add matching hierarchical constants in `Common/Constants/ErrorCodes.cs`:
  ```csharp
  public static class Customers
  {
      public static class Request { public const string Invalid = "Customers.Request.Invalid"; }
      public static class Email { public const string AlreadyRegistered = "Customers.Email.AlreadyRegistered"; }
  }
  ```

---

## 5. The `GeneralResult<T>` Envelope

**Every service method returns `GeneralResult<T>`; every controller returns it (mapped to HTTP status).**

```csharp
// Success
return GeneralResult<CustomerDto>.Ok(customerDto);

// Failure
return GeneralResult<CustomerDto>.Fail(
    Errors.NotFound("Customer not found.", ErrorCodes.Customers.NotFound));
```

### Error factories (`Common/GeneralResult/Errors.cs`)
| Factory | Use for | HTTP |
|---------|---------|------|
| `Errors.Validation(msg, code)` | Bad input / model state | 400 |
| `Errors.Unauthorized(msg, code)` | Auth failures | 401 |
| `Errors.NotFound(msg, code)` | Missing resource | 404 |
| `Errors.Conflict(msg, code)` | Duplicate / state conflict | 409 |
| `Errors.Failure(msg, code)` | Generic operational failure | 500 / context |

### Controller → HTTP mapping pattern
```csharp
var result = await _service.DoAsync(dto);
if (!result.Success)
{
    return result.Errors.Any(e => e.Type == Errors.ConflictType)
        ? Conflict(result)
        : BadRequest(result);
}
return Ok(result);
```
(See `AuthController` for the canonical examples.)

### Uncaught exceptions
Handled globally by `ExceptionHandlingMiddleware` → RFC 7807 `ProblemDetails` with `traceId`. Don't catch-and-swallow in services unless you can add meaningful context.

---

## 6. Multi-Tenancy Conventions

- **Every tenant-owned entity implements `ITenantScoped`** and has a `Guid TenantId` property. The global query filter applies automatically.
- **Never set `TenantId` manually in business logic** — it comes from the current tenant context. (For create flows where the entity is saved under a just-created tenant — e.g. registration — wrap the save in `using (_accessor.UseTenant(tenantId, userId, role)) { ... }`.)
- **Read context** is populated by `CurrentTenantMiddleware` from JWT claims. Don't read tenant from route/body when the user is authenticated.
- **Cross-tenant queries** (rare, e.g. webhook channel lookup by external ID) must use `using var scope = accessor.SuppressTenantFilter();` and include a comment explaining why.
- **Background jobs** (Phase 2+) must set the tenant context themselves before doing work.
- When `HasCurrentTenant == false` and the filter isn't suppressed, **zero rows are returned** — this is intentional leak prevention.

---

## 7. Repository & Unit-of-Work Conventions

- Start from `IGenericRepository<T>` for basic CRUD. Add a specialized repo (`I<Entity>Repository : IGenericRepository<T>`) only when you need entity-specific queries.
- Repositories live in `TagerAI.DAL/Repositories/<Area>/`, paired interface + implementation.
- Register specialized repos in `DAL/ServiceExtension/ServiceExtension.cs` → `AddDAL`, and expose them on `IUnitOfWork` + `UnitOfWork`.
- **Never call `DbContext` directly from BLL.** Go through `IUnitOfWork` (or an injected repository interface).
- **Transactions:** `UnitOfWork.SaveChangesAsync` is the commit. For multi-step creates (registration, order creation), wrap all `AddAsync` calls before a single `SaveChangesAsync`, or use an explicit `IDbContextTransaction`.
- **Timestamps** are set automatically by `AppDbContext.SaveChangesAsync`. Don't set `CreatedAt`/`UpdatedAt` in service code (the override handles it; setting them is redundant but harmless).

---

## 8. Entity Configuration

- **Fluent API only.** No data annotations on entity classes (annotations live on DTOs only).
- Each entity has a dedicated `*Configuration : IEntityTypeConfiguration<Entity>` in `DAL/Data/Configurations/<Domain>/`.
- `AppDbContext.OnModelCreating` auto-discovers all configs via `ApplyConfigurationsFromAssembly` — you don't register them manually.
- Always configure:
  - Table mapping (implicit via snake-case, but set `HasMaxLength` etc.).
  - Required (`IsRequired()`) and unique constraints (`HasIndex(...).IsUnique()`).
  - Foreign keys + cascade behavior.
  - Composite keys on junction tables (`HasKey(...)`).
- Shared interfaces:
  - `IHasTimestamps` → `CreatedAt`, `UpdatedAt`.
  - `IAuditableEntity` → `IHasTimestamps` + `CreatedBy`, `UpdatedBy`.
  - `ISoftDeletable` → `DeletedAt`.
  - `ITenantScoped` → `TenantId`.

---

## 9. Auth Conventions

- **JWT access token (15-min)** carries: `NameIdentifier` (userId), `Email`, `Name`, `Jti`, `platform_role`, `tenant_id`, `tenant_role`.
- **Role claim type** is `"platform_role"` (configured in `Program.cs`).
- **Refresh tokens** are random, **SHA-256 hashed in DB**, rotated on use, reuse-detected. Plain token returned to client only.
- **Two-tier roles:**
  - Platform: `Admin` | `Merchant` (Identity roles, claim `platform_role`).
  - Tenant: `Owner` | `Agent` | `Viewer` (from `tenant_memberships.role`, claim `tenant_role`).
- Use `ClaimsPrincipalExtensions` helpers: `GetUserId()`, `GetTenantId()`, `GetTenantRole()`, `IsAdmin()`, `IsOwner()`, `IsAgentOrAbove()`, `HasTenantAccess()`.
- **Never return different errors for "wrong email" vs "wrong password"** on login — always `InvalidCredentials`.
- **Forgot-password always returns 200** — no email enumeration.

---

## 10. Controller Conventions

- `[ApiController]` + `[Route("api/<resource>")]` on the class.
- Constructor-inject services; never new up dependencies.
- `[ProducesResponseType(typeof(GeneralResult<T>), StatusCodes.StatusXXX)]` on every action for OpenAPI accuracy.
- Map `GeneralResult` failures to the right HTTP status (Conflict → 409, NotFound → 404, Unauthorized → 401, Validation → 400, else 400/500).
- Protect endpoints with `[Authorize]` (and optionally `[Authorize(Roles = ...)]` / custom policies).
- Use `[EnableRateLimiting("auth-ip-limit")]` only on password-bearing endpoints; use `[DisableRateLimiting]` on token-only endpoints (refresh, logout).
- Read user/tenant from `User` (the `ClaimsPrincipal`), not from the request body.

---

## 11. Logging

- **Serilog** is configured in `Program.cs` (`builder.Host.UseSerilog(...)`) with console sink and `Serilog:MinimumLevel` from `appsettings.json`.
- Use structured logging:
  ```csharp
  _logger.LogInformation("Webhook processed: tenant {TenantId}, conversation {ConversationId}", tenantId, convId);
  ```
- Don't log secrets, tokens, passwords, or PII beyond what's needed.
- Log at the right level: `LogWarning` for handled/expected problems (duplicate messages, missing channels), `LogError` for unhandled exceptions, `LogInformation` for normal flow milestones.

---

## 12. Channel / External-Provider Conventions

- All channels implement `IChannelProvider` (`ChannelType`, `ValidateSignature`, `ParseWebhookPayload`, `SendMessageAsync`, `RefreshAccessTokenAsync`).
- `IChannelProviderFactory.GetProvider(channelType)` resolves them — register new providers in `BLL/ServiceExtension/ServiceExtension.AddBLL`.
- External HTTP clients use `IHttpClientFactory` (`AddHttpClient<T>()`) — never `new HttpClient()`.
- **Retry on 429** with exponential backoff (Instagram uses 1s→2s→4s; match that).
- **Webhook controllers** must validate HMAC before anything else, process synchronously only what's needed to return 200 within 5s, and defer heavy work to background jobs (Phase 2+).
- **Token storage must be encrypted at rest** (AES-256 per schema) — `ITokenEncryptionService` is a pending TODO; implement before any non-local environment.

---

## 13. Git / Commit Conventions

- Branch from `dev` for features (`feat/<story-id>-<slug>`), `main` for hotfixes.
- Conventional-commit prefixes: `feat:`, `fix:`, `chore:`, `docs:`, `refactor:`, `test:`.
- Keep PRs scoped to one story or concern.
- Never commit secrets — use User Secrets locally (see [DEVELOPMENT.md §2](./DEVELOPMENT.md)).

---

## 14. Do / Don't Quick Reference

✅ **Do**
- Return `GeneralResult<T>` from services and controllers.
- Use `IUnitOfWork` for persistence; specialized repos for entity queries.
- Configure entities via Fluent API.
- Implement `ITenantScoped` on tenant-owned entities.
- Add FluentValidation validators + `ErrorCodes` for every new request shape.
- Map errors to correct HTTP statuses in controllers.
- Hash refresh tokens; plan to encrypt channel tokens.

❌ **Don't**
- Expose entities directly in API responses.
- Bypass the tenant filter without a scoped `using` + comment.
- Edit existing migrations.
- Use data annotations on entities (only DTOs).
- Reveal which auth field was wrong on login failure.
- Return different responses for "email exists" vs "doesn't" on forgot-password.
- Commit secrets to `appsettings.json`.
- Add a project reference that breaks the `API → BLL → DAL → Common` order.
