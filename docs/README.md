# TagerAI Backend — Documentation

This folder is the source of truth for anyone working on the TagerAI backend. Start here, then drill into the specific doc you need.

## What is TagerAI?

TagerAI is a **multi-tenant SaaS platform for social-media fashion sellers** (Egyptian market, scoped to Instagram for MVP). It lets merchants manage customer conversations, orders, products, and customers in one place — starting as a manual operational tool and progressively layering AI assistance and autonomy on top.

The product roadmap has three phases:

| Phase | Name | Goal |
|-------|------|------|
| **Phase 1** | Manual Core Platform | Functional end-to-end workflow without AI. Merchant can receive Instagram DMs, create orders, manage customers, export CSV. |
| **Phase 2** | AI Assistant | AI assists the merchant — suggests replies, extracts orders, tags customers. Merchant always approves. |
| **Phase 3** | AI Autonomous + Advanced | Explicit opt-in autonomous AI actions (auto-confirm orders, proactive follow-ups, stock predictions). Default is always OFF. |

## Document Index

Frontend teams implementing Inbox and Chat should use [M02_M03_FRONTEND_API.md](./M02_M03_FRONTEND_API.md) as the current REST, SignalR, pagination, and state-management contract.

For the shared Azure developer environment, Aspire deployment, Azure DevOps setup, Meta callback configuration, and the optional Angular deployment appendix, use [AZURE_DEV_DEPLOYMENT.md](./AZURE_DEV_DEPLOYMENT.md).

| Document | Read this when… |
|----------|-----------------|
| [**PROJECT_CONTEXT.md**](./PROJECT_CONTEXT.md) | You need a quick orientation to the product, stack, and what's done. Start here. |
| [**ARCHITECTURE.md**](./ARCHITECTURE.md) | You need to understand the layered architecture, dependency flow, and cross-cutting concerns (tenancy, auth, realtime). |
| [**IMPLEMENTATION_STATUS.md**](./IMPLEMENTATION_STATUS.md) | You need to know exactly what stories are done, in progress, or pending — mapped to the implementation plan. |
| [**API_REFERENCE.md**](./API_REFERENCE.md) | You're integrating with the API or adding endpoints. Covers auth, conventions, error format, and current endpoints. |
| [**DEVELOPMENT.md**](./DEVELOPMENT.md) | You're setting up the project locally or need to run/test/deploy it. |
| [**AI_SYS_03_AI_SYS_06_IMPLEMENTATION_PLAN.md**](./AI_SYS_03_AI_SYS_06_IMPLEMENTATION_PLAN.md) | You need the Aspire, Redis, Agent Framework, or DevUI implementation and validation contract. |
| [**CONVENTIONS.md**](./CONVENTIONS.md) | You're writing code and need to match existing patterns (naming, DTOs, results, tenancy, error codes). |

## Authoritative Source Documents

These two files live **outside the repo** (in `F:\iti\Graduation Project\`) and are the original design source of truth. The docs in this folder are derived from them and kept in sync with the actual code:

- `TagerAI_Database_Schema.md` — Full PostgreSQL schema, v1.0 Operational Core.
- `TagerAI_Implementation_Plan.md` — 36 user stories + 7 system stories across 3 phases, with dependencies and acceptance criteria.

When the code and these documents disagree, **the code wins for "what exists today"** and **the source docs win for "what should exist."** Open an issue or update both.

## Stack at a Glance

| Layer | Technology |
|-------|-----------|
| Runtime | .NET 10 (ASP.NET Core) |
| Orchestration | .NET Aspire (`TagerAI.API.AppHost`) |
| ORM | Entity Framework Core 10 + Npgsql (PostgreSQL) |
| Naming | `EFCore.NamingConventions` → snake_case DB columns |
| Auth | ASP.NET Core Identity + JWT Bearer + refresh token rotation |
| Realtime | SignalR (`/hubs/inbox`) |
| Validation | FluentValidation (auto-validation enabled) |
| API Docs | OpenAPI + Scalar (dev only) |
| Logging | Serilog (console sink) |
| Rate Limiting | Fixed-window per IP (auth endpoints: 5 req / 15 min) |
| Channel Integration | Instagram Graph API v19.0 (webhook ingestion + outbound) |

## Repository Layout (high level)

```
TagerAI-backend/
├── docs/                       ← you are here
├── TagerAI.API/                ← Presentation: controllers, hubs, middleware, Program.cs
├── TagerAI.BLL/                ← Business Logic: services, DTOs, validators, providers
├── TagerAI.DAL/                ← Data Access: DbContext, models, configs, repos, migrations
├── TagerAI.Common/             ← Shared: constants, GeneralResult, tenancy accessor
├── TagerAI.BLL.Tests/          ← xUnit tests
├── TagerAI.API.AppHost/        ← Aspire host (PostgreSQL + API)
└── TagerAI.API.ServiceDefaults/← Aspire shared service defaults (telemetry, health)
```

Dependency flow is strictly unidirectional: **API → BLL → DAL → Common**. See [ARCHITECTURE.md](./ARCHITECTURE.md) for the full dependency rules.
