# TagerAI — AI System Sprint Backlog (Sprint 1 & Sprint 2)
**Derived from:** `TagerAI_AI_Implementation_Plan_v5_FINAL.md`
**Builds on top of (already shipped):** `TagerAI_Implementation_Plan.md` v2.0 — Manual Core Platform (Phase 1)
**Stack:** Microsoft Agent Framework · Microsoft.Extensions.AI (MEAI) · Azure AI Foundry (Poland Central, stateless) · .NET Aspire (local orchestration) · Agent Framework DevUI (agent tracing)
**Prepared by:** Scrum Master / AI Team Lead
**Status:** Ready for team sprint planning — open items flagged throughout must be confirmed in planning, not assumed

---

## Table of Contents

1. [Purpose & How to Read This](#1-purpose--how-to-read-this)
2. [Reference Documentation](#2-reference-documentation)
3. [What's Already Built (Phase 1 Manual Core)](#3-whats-already-built-phase-1-manual-core)
4. [Architecture Recap](#4-architecture-recap)
5. [Two-Sprint Overview](#5-two-sprint-overview)
6. [Sprint 1 — Live Path](#6-sprint-1--live-path-message--reviewable-draft-or-reply)
7. [Sprint 2 — Background Path + Stretch](#7-sprint-2--background-path--stretch)
8. [Team Ownership](#8-team-ownership--workstreams)
9. [Open Items & Risks](#9-open-items--risks-carried-forward)
10. [Dependency Graph](#10-dependency-graph)
11. [Story Point Summary](#11-story-point-summary)

---

## 1. Purpose & How to Read This

This backlog turns the architecture in `TagerAI_AI_Implementation_Plan_v5_FINAL.md` into two sprints of concrete, estimable stories. Every story below is one of two kinds:

- **`AI-SYS-xx`** — infrastructure/engineering-enablement stories (provider wiring, schema, background job plumbing, local dev tooling). Nobody outside the team "uses" these directly, but nothing else compiles or runs without them.
- **`US-x`** — the eight user-facing stories from v5 §3, kept under their original numbering (`US-1`–`US-8`) so this document stays traceable back to the source plan.

### Reading Guide

| Symbol | Meaning |
|---|---|
| 🔴 **Blocks On** | Story cannot start until the listed story (in *this* AI plan) is done |
| 🔗 **Depends On — Manual/Phase-1** | Prerequisite already delivered (or assumed delivered) in the manual-flow implementation plan — called out separately from 🔴 because it's cross-plan, not cross-story |
| 📋 **Implementation Notes** | Decisions, constraints, open questions that must be resolved before or during the story |
| 🟢 **Enables** | Stories that become unblocked once this is done |
| ✅ **Acceptance Criteria** | Definition of done |

### Story Points — Fibonacci Scale (same scale as the manual-flow plan)

| Points | Meaning |
|---|---|
| 1–2 | Trivial / very small, isolated |
| 3 | Small — one concern |
| 5 | Medium — a few moving parts |
| 8 | Large — multiple components, cross-layer |
| 13 | Very large — consider splitting |

> **Note on estimates:** v5 does not carry story points — the ones below are this plan's first pass, sized against the same scale the team already calibrated against `M-01 = 8` in Phase 1. Re-validate with planning poker before committing; don't treat these as locked.

---

## 2. Reference Documentation

The team should read these before Sprint 1 planning, not during implementation:

| Topic | Link | Relevance |
|---|---|---|
| Microsoft Agent Framework overview | learn.microsoft.com/en-us/agent-framework/overview | Defines `AIAgent`, the abstraction all five agents (`OrchestratorAgent`, `OrderAgent`, `CustomerReplyAgent`, `MerchantTasksAgent`, `MemoryAgent`) are built on |
| Microsoft.Extensions.AI | learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai | `IChatClient` — the provider-agnostic layer under every agent (v5 §1.3) |
| Azure AI Foundry overview | learn.microsoft.com/en-us/azure/foundry/what-is-foundry | The Poland Central resource is a Foundry-kind resource but is called **statelessly**, as a plain Azure-OpenAI-compatible endpoint — not adopting Foundry's stateful Agent Service/threads |
| Foundry Agents — memory usage | learn.microsoft.com/en-us/azure/foundry/agents/how-to/memory-usage | Foundry's native memory store exists but is **deliberately not used** — see US-8. Read this so the team understands what's being traded off, not just what's being built |
| Semantic Kernel — embedding generation | learn.microsoft.com/en-us/semantic-kernel/concepts/vector-store-connectors/embedding-generation | One candidate abstraction for `PgVectorEmbeddingService` (US-2 / AI-SYS-04) — see open item on embedding-library choice |

**Aspire and DevUI** aren't named in v5, but the person requesting this backlog asked for them explicitly — they're folded in as dev-experience stories (`AI-SYS-03`, `AI-SYS-06`) rather than user-facing stories, since they don't change what ships to a merchant.

---

## 3. What's Already Built (Phase 1 Manual Core)

Per `TagerAI_Implementation_Plan.md` v2.0, Sprints 0–3 delivered:

`SYS-01` (multi-tenant DB) · `SYS-02` (auth) · `SYS-03` (Instagram webhook + SignalR hub) · `SYS-05` (CI/CD) · `SYS-07` (feature flags) · `M-01` (merchant auth) · `AD-01` (admin auth) · `M-02` (unified inbox) · `M-03` (real-time chat) · `M-07` (customer profiles CRUD) · `M-14` (product catalog) · `M-21` (attach product in chat) · `M-10` (order details) · `M-09` (order status tracking) · `M-11` (manual order confirmation) · `M-08` (CSV export)

From `TagerAI_Database_Schema.md` v1.0, the following tables already exist and are reused (not rebuilt) by this AI plan: `tenant_features` (feature flags, `FeatureKeys.cs` already lists every AI key this plan needs — `ai_reply_suggestions`, `ai_order_extraction`, `ai_auto_send`, `ai_profile_building`, `ai_auto_tagging`), `customers`, `conversations`, `messages`, `customer_tags` / `customer_tag_relations`, `conversation_tags` / `conversation_tag_relations` (both already carry a `source: manual|ai` column and `ai_confidence`), `products` / `product_variants` / `product_variant_size_stocks`, `orders` / `order_items` / `order_status_history`.

**⚠️ Not confirmed present — verify in Sprint 1 planning, don't assume:**
- An `order_drafts` table with an `Items` array, referenced throughout v5 (§2, US-2) — **does not appear** in `TagerAI_Database_Schema.md` v1.0. Either it was added in a schema revision not included in this analysis, or it needs to be created as new work under `AI-SYS-04`. Flagged as **Open Item #1**.
- `SYS-18` (Background Job Processing / Hangfire) — listed as Phase-2 scope in the old plan, not in the Phase-1 Sprint 0–3 delivery list. If it was never built, `AI-SYS-07` (Sprint 2) is a from-scratch Hangfire setup, not an extension. Flagged as **Open Item #2**.

---

## 4. Architecture Recap

*(Condensed from v5 §1 — full detail lives in the source doc; read it before Sprint 1.)*

**Live path** (fires per inbound message): `OrchestratorAgent` (cheap, classification-only) → branches to exactly one of `OrderAgent` (purchase intent) or `CustomerReplyAgent` (everything else). Both converge into a plain-C# **guardrail service** — no LLM, no exceptions. Only orchestrator *code* (never an agent) can trigger a send. The orchestrator gates high-confidence purchases toward auto-send (Sprint 2 stretch, `US-6`); everything else becomes a reviewable draft pushed to the merchant via the existing SignalR inbox.

**Background path** (never blocks the live response): `MerchantTasksAgent` (behavioral tags + preferences) and `MemoryAgent` (conversation summarization) run on order-confirm or a daily schedule. Neither agent writes to the DB itself — each returns structured output to its own BLL orchestrator (`AiInsightsOrchestrator`, `AiMemoryOrchestrator`), which persists through the normal Repository/UoW pattern.

**Provider layer:** `Microsoft.Extensions.AI`'s `IChatClient` under `AIAgent`, one keyed client per agent via DI. All agents on GPT-4o-mini for these two sprints — **confirm the exact deployment type/version on the Poland Central resource before Sprint 1 starts** (Standard retired March 2026; Global Standard retires October 2026 — not an immediate blocker, but must not go unverified).

**Tools:** every tool is read-only and tenant-scoped; no tool ever writes or sends. `OrchestratorAgent` has zero tools.

---

## 5. Two-Sprint Overview

| Sprint | Focus | Infra Stories | User Stories |
|---|---|---|---|
| **Sprint 1** | Live path — message in, reviewable draft/reply out | `AI-SYS-01` → `AI-SYS-06` | `US-1`, `US-2`, `US-3`, `US-4`, `US-5` |
| **Sprint 2** | Background path, then stretch | `AI-SYS-07`, `AI-SYS-08` | `US-7`, `US-8`, then `US-6` (stretch, cut first) |

**If the team is only 3 people:** fold Sprint 2's background-agent workstream into whichever of Sprint 1's three live-path workstreams finishes first; treat `US-6` as in-scope only if there's real slack — this mirrors v5 §4's own guidance.

---

## 6. Sprint 1 — Live Path (message → reviewable draft or reply)

### 6.1 Infrastructure Stories

---

#### AI-SYS-01 · Azure AI Foundry Provider Wiring & DI
`Sprint 1` | `Priority: HIGHEST` | `Story Points: 5`

##### 🔴 Blocks On
- Nothing — start Day 1 of Sprint 1, in parallel with `AI-SYS-02`.

##### 🔗 Depends On — Manual/Phase-1
- **SYS-07** — reuses the exact `tenant_features` gating pattern; `FeatureKeys.cs` already defines the AI flags this plan needs.
- **SYS-05** — CI/CD pipeline exists and must be extended (see `AI-SYS-02`).

##### 📋 Implementation Notes
- Confirm the exact GPT-4o-mini deployment type/version on the Poland Central resource **before any agent code merges** — this is a hard prerequisite, not a nice-to-have.
- Endpoint/key/deployment names bound from Secrets Manager via `AiProviderOptions` (`TagerAI.Common/Config`) — never hardcoded, never in config files, same rule as the manual-flow plan's `SYS-10`.
- Each agent takes its own **keyed** `IChatClient` via DI — swapping one agent's model later is a registration change, not a code change.
- The Foundry resource is called **statelessly** — no persistent thread state stored in Foundry. All session state lives in TagerAI's own Postgres/Redis per the Context & Session Strategy (v5 §1.12).

##### 🟢 Enables
`US-1`, `US-2`, `US-3` (Sprint 1); `US-7`, `US-8` (Sprint 2) — every agent needs a working provider layer.

##### ✅ Acceptance Criteria
- [ ] `AzureOpenAiProviderFactory` (`TagerAI.AI/Providers`) builds a Microsoft.Extensions.AI `IChatClient` per configured deployment name
- [ ] `AiServiceCollectionExtensions.AddTagerAiServices()` registers one keyed `IChatClient` per agent (`orchestrator`, `order-agent`, `customer-reply-agent`, `merchant-tasks-agent`, `memory-agent`)
- [ ] API key/endpoint bound from Secrets Manager via `AiProviderOptions` — verified by code review, no literal secrets anywhere in the diff
- [ ] GPT-4o-mini deployment type/version confirmed and documented in `AiProviderOptions`/README before this story is marked Done
- [ ] Startup validation (or health-check endpoint) confirms the Foundry endpoint is reachable before the API accepts traffic
- [ ] Transient-fault retry/backoff policy configured centrally on the `IChatClient` pipeline — no bespoke per-agent retry loops

---

#### AI-SYS-02 · TagerAI.AI Project Scaffolding + CI Pipeline
`Sprint 1` | `Priority: HIGHEST` | `Story Points: 3`

##### 🔴 Blocks On
- Nothing — can run in parallel with `AI-SYS-01`.

##### 🔗 Depends On — Manual/Phase-1
- **SYS-05** — GitHub Actions workflow already exists and must be extended to pick up the new project.
- **SYS-01** — EF Core Migrations tooling and multi-tenant conventions are reused, not reinvented.

##### 📋 Implementation Notes
- Reference chain stays acyclic: `Common ← DAL ← AI ← BLL ← API` (v5 §7). `TagerAI.AI` references `TagerAI.DAL` + `TagerAI.Common` only; `TagerAI.BLL` adds a reference to `TagerAI.AI` on top of what it already has.
- The three BLL orchestrators (`AiMessageOrchestrator`, `AiInsightsOrchestrator`, `AiMemoryOrchestrator`) live in `TagerAI.BLL/Orchestrators`, alongside existing orchestrators — persistence is a BLL concern, not an AI-SDK concern.

##### 🟢 Enables
Every other story in this backlog — nothing compiles without this.

##### ✅ Acceptance Criteria
- [ ] `TagerAI.AI` class library created, referencing only `TagerAI.DAL` + `TagerAI.Common`
- [ ] `TagerAI.BLL` updated to reference `TagerAI.AI`
- [ ] Folder structure matches v5 §7: `Agents/`, `Tools/`, `Guardrails/`, `Embeddings/`, `Providers/`, `Prompts/Resources/`
- [ ] `TagerAI.AI` added to the GitHub Actions build/test workflow — verified by a green CI run on a throwaway PR
- [ ] `IPromptProvider` / `ResourcePromptProvider` scaffolded with placeholder `.prompt.txt` files for all five agents (`orchestrator`, `order-agent`, `customer-reply-agent`, `merchant-tasks-agent`, `memory-agent`)
- [ ] Empty `AiMessageOrchestrator`, `AiInsightsOrchestrator`, `AiMemoryOrchestrator` classes exist in `TagerAI.BLL/Orchestrators`, ready for Sprint 1/2 stories to fill in

---

#### AI-SYS-03 · .NET Aspire Local Orchestration AppHost
`Sprint 1` | `Priority: HIGH` | `Story Points: 5`

##### 🔴 Blocks On
- `AI-SYS-02`

##### 🔗 Depends On — Manual/Phase-1
- **SYS-01** (Postgres), **SYS-03** (webhook/SignalR services need to be part of the local graph), **SYS-05** (env naming: dev/staging/prod already agreed).

##### 📋 Implementation Notes
- This is a **dev-experience story, not a production topology change** — production deployment stays on the existing SYS-05 CI/CD pipeline. Aspire only affects local `dotnet run` workflows.
- Wires API, Postgres (pgvector-enabled), and Redis (session cache per v5 §1.12) into one local dev graph with service discovery, replacing manual docker-compose juggling.
- Use the Aspire dashboard for local distributed traces before `AI-SYS-06` (DevUI) is wired — they're complementary, not redundant: Aspire shows service-level traces, DevUI shows agent-internal traces.

##### 🟢 Enables
Faster local iteration for every Sprint 1/2 story. Not a hard blocker for any user story, but strongly recommended before `US-2` (embeddings + pgvector) work starts.

##### ✅ Acceptance Criteria
- [x] `TagerAI.AppHost` (Aspire) project added, referencing API, a pgvector-enabled Postgres resource, and a Redis resource
- [x] `dotnet run` on the AppHost brings up API + Postgres + Redis + Aspire dashboard in one command
- [x] Connection strings/service discovery flow from Aspire into local config — no hardcoded local ports left over from the pre-Aspire setup
- [x] README updated with Aspire-based local dev instructions
- [x] Aspire dashboard confirmed to show at least one end-to-end trace spanning API → `TagerAI.AI` provider call (smoke test, not just "it launched")

---

#### AI-SYS-04 · Schema Migrations — AI Fields + product_embeddings
`Sprint 1` | `Priority: HIGHEST` | `Story Points: 5`

##### 🔴 Blocks On
- `AI-SYS-02`

##### 🔗 Depends On — Manual/Phase-1
- **SYS-01** (multi-tenant DB, EF Core Migrations, tenant_id isolation pattern — every new table follows the exact same convention).
- **M-14** (Products / ProductVariants / ProductVariantSizeStocks — the embedding source text and the resolution target).
- **M-09 / M-10** (order flow) — the target shape for `ai_meta` needs to align with whatever the order-draft concept actually is; see Open Item #1.

##### 📋 Implementation Notes
- `order_drafts`: `ADD source VARCHAR(20) DEFAULT 'manual'`, `ADD ai_meta JSONB NULL`. One row per conversation always — unconditional upsert on `conversation_id`. On order confirm: `Items` resets to `[]`, `source`/`ai_meta` reset to defaults. **Confirm this table's actual current shape with the team first — see Open Item #1.**
- `product_embeddings` (new): `id`, `tenant_id`, `product_variant_id` FK, `embedding vector(1536)`, `updated_at`. One embedding per variant (name + description + category + variant color); size/stock is resolved by an exact SQL filter afterward, never asked of the embedding.
- `orders`: `ADD undo_deadline TIMESTAMPTZ NULL`, `ADD auto_send_status VARCHAR NULL` — needed only for `US-6` (Sprint 2 stretch), but adding the columns now avoids a second migration later.
- **pgvector allow-listing** on the Postgres host must be verified before scheduling any embeddings work — Azure Database for PostgreSQL Flexible Server needs this enabled via server parameters, not just `CREATE EXTENSION`.
- **Embedding-generation library decision needed here**: Microsoft.Extensions.AI's `IEmbeddingGenerator<string, Embedding<float>>` vs. Semantic Kernel's embedding connector (see Reference Documentation). Both point at the same Foundry resource — this is about which abstraction the team standardizes on, not a capability gap. Decide before `PgVectorEmbeddingService` is implemented.
- Confirm `tenant_features` seeded with `ai_order_extraction=on`, `ai_reply_suggestions=on`, `ai_auto_send=off` for the pilot tenant(s) — all keys already exist in `FeatureKeys.cs`, this is a data/seed task, not a schema task.

##### 🟢 Enables
`US-2` (needs `product_embeddings` + `ai_meta`), `US-6` (needs `undo_deadline`/`auto_send_status`).

##### ✅ Acceptance Criteria
- [ ] EF Core migration adds `source` / `ai_meta` to the order-draft entity (name TBD pending Open Item #1) with correct defaults
- [ ] EF Core migration creates `product_embeddings` with FK to `product_variants`, tenant-scoped, `vector(1536)` column type
- [ ] EF Core migration adds `undo_deadline` / `auto_send_status` (nullable) to `orders`
- [ ] `CREATE EXTENSION vector` confirmed working on dev **and** staging Postgres hosts — allow-listing verified with whoever owns the Azure resource, not assumed
- [ ] `tenant_features` rows for `ai_order_extraction` and `ai_reply_suggestions` flipped to `on` for pilot tenant(s); `ai_auto_send` stays `off`
- [ ] Standard tenant-scoped global query filter applied to `product_embeddings`, matching every other tenant table
- [ ] Confirmed against v5 §2's "Not building" list: `workflow_checkpoints`, `tool_approval_requests`, `foundry_thread_id`, and a `prompts` table are explicitly **not** created in this migration

---

#### AI-SYS-05 · Live Trigger Infra (BackgroundService + Channel\<T\>)
`Sprint 1` | `Priority: HIGH` | `Story Points: 5`

##### 🔴 Blocks On
- `AI-SYS-01`, `AI-SYS-02`

##### 🔗 Depends On — Manual/Phase-1
- **SYS-03** — the webhook already durably persists every incoming message before this fires. A lost in-memory job here means a missed suggestion, not lost data — that's what makes skipping Hangfire in Sprint 1 acceptable.
- **SYS-01** (Messages table).

##### 📋 Implementation Notes
- No Hangfire in Sprint 1 — deliberate. `AiMessageProcessingService` in `TagerAI.API/BackgroundServices` reads from an in-process `Channel<T>`, invoked right after the existing SYS-03 webhook handler persists the message.

##### 🟢 Enables
`US-1`, `US-2`, `US-3` — the entire live path needs somewhere to run without blocking the webhook response.

##### ✅ Acceptance Criteria
- [ ] `AiMessageProcessingService : BackgroundService` consumes a `Channel<IncomingMessageEvent>` and invokes `AiMessageOrchestrator`
- [ ] Webhook handler writes to the channel **after** — not instead of — its existing durable message save; webhook response time stays within the existing 5s SLA from SYS-03
- [ ] Channel is bounded with a documented capacity and a documented backpressure/drop policy
- [ ] Service degrades gracefully on restart: in-flight channel items are lost by design (documented), no crash on shutdown
- [ ] Structured logging on every dequeue: `conversation_id`, `tenant_id`, elapsed time to first agent response

---

#### AI-SYS-06 · Agent Framework DevUI Integration (dev-only)
`Sprint 1` | `Priority: MEDIUM` | `Story Points: 3`

##### 🔴 Blocks On
- `AI-SYS-01`, `AI-SYS-02`

##### 🔗 Depends On — Manual/Phase-1
- None directly — pure dev tooling addition.

##### 📋 Implementation Notes
- DevUI gives the team a visual trace of each agent invocation (prompt in, tool calls, output, latency) so prompts/tool wiring can be iterated on without round-tripping through the full webhook → SignalR → chat UI path.
- Should run against the Aspire-hosted local stack (`AI-SYS-03`) so it shares the same Postgres/Redis as everything else.

##### 🟢 Enables
Faster prompt iteration for `US-1`/`US-2`/`US-3`. Not required for any story's Definition of Done, but strongly recommended before prompt-tuning work starts.

##### ✅ Acceptance Criteria
- [x] DevUI runs locally against `OrchestratorAgent`, `OrderAgent`, and `CustomerReplyAgent` with real or seeded conversation context
- [x] DevUI is excluded from every deployed environment — gated behind a launch profile / environment check, not just "we won't deploy it"
- [x] Team can replay a saved conversation transcript through DevUI and see per-agent latency and tool-call detail without hitting the live Instagram webhook
- [x] README onboarding note added: how to launch DevUI alongside the Aspire AppHost

---

### 6.2 User Stories

---

#### US-1 · Fast Intent Routing
`Sprint 1` | `Priority: HIGHEST` | `Story Points: 5`

##### 🔴 Blocks On
- `AI-SYS-01`, `AI-SYS-02`, `AI-SYS-05`

##### 🔗 Depends On — Manual/Phase-1
- **SYS-03** — this is "every inbound message"; the webhook is the trigger.
- **M-02** — where the eventual reply/draft surfaces.
- The **50-conversation Egyptian Arabic/Franco test dataset** the old plan's Appendix B says should have been collected during Phase 1. **Confirm this dataset actually exists and is accessible before Sprint 1 planning** — if it was only ever a plan line item and never collected, gathering it becomes a pre-req task blocking this story's Done state.

##### 📋 Implementation Notes
- `OrchestratorAgent` has no tools — classification only, using its own keyed `IChatClient`.
- **Naming discipline:** `OrchestratorAgent` (the AI classification agent) and `AiMessageOrchestrator` (the BLL orchestrator that calls it, branches, guardrails, persists, sends) are two different things. Agree on this distinction as a team before writing code — it's easy to conflate in conversation and in code review.

##### 🟢 Enables
`US-2` (purchase branch), `US-3` (everything-else branch), `US-5` (complaint → urgent tag reuses this same classification call, zero extra AI spend).

##### ✅ Acceptance Criteria
- [ ] `OrchestratorAgent` classifies every inbound message into exactly one of `purchase | inquiry | complaint | followup | unclear`, returned as structured (never free-text) output
- [ ] Classification completes fast enough that end-to-end reply-suggestion latency still lands within the existing ~4s target from the manual-flow plan's `AI-06`
- [ ] `AiMessageOrchestrator` branches deterministically: `purchase` → `OrderAgent`; everything else → `CustomerReplyAgent`
- [ ] Validated against the 50-conversation Arabic/Franco dataset at **≥85% intent accuracy**, measured and recorded before any downstream story depends on it
- [ ] `unclear` intent is always explicitly logged for prompt-quality review — it never silently falls through unnoticed
- [ ] `OrchestratorAgent` has zero tools registered — enforced by code review

---

#### US-2 · Order Extraction with Catalog Resolution
`Sprint 1` | `Priority: HIGHEST` | `Story Points: 13`

##### 🔴 Blocks On
- `US-1`, `AI-SYS-04` (product_embeddings + ai_meta columns), `AI-SYS-01`

##### 🔗 Depends On — Manual/Phase-1
- **M-14** — Product Catalog is both the embedding source text and the SQL resolution target for `search_active_products`.
- **M-09 / M-10** — the order/order-detail flow this draft eventually feeds into.
- **SYS-01** — tenant-scoped DB conventions.

##### 📋 Implementation Notes
- `search_active_products` tool resolves `query, size?, color?` → candidate `ProductId`/`ProductVariantId` via the embedding; the **final `SizeStockId` is always picked by an exact SQL filter**, never the embedding.
- Output maps directly into the existing order-draft `Items` shape — no new fields added to that array.
- Overall confidence, per-field confidence, and `missingFields` land in `ai_meta`.
- This is the single largest story in Sprint 1 — consider whether it should be split (embedding pipeline vs. extraction agent vs. resolution logic) once the team scopes it in planning poker; 13 points is "large, consider splitting" on the team's own scale.

##### 🟢 Enables
`US-4` (guardrail cross-checks this output), `US-6` (Sprint 2 stretch auto-send consumes this draft + its confidence).

##### ✅ Acceptance Criteria
- [ ] `OrderAgent` resolves every mentioned product to a real `ProductId`/`ProductVariantId`/`SizeStockId` via `search_active_products` — never invents an ID
- [ ] Embedding pipeline populates `product_embeddings` for every active product variant (name + description + category + variant color), kept in sync on create/update through M-14's existing write paths
- [ ] Size/stock resolution is always an exact SQL filter against `product_variant_size_stocks`, never resolved by similarity search
- [ ] Output maps into the existing order-draft `Items` array unchanged — no schema drift
- [ ] Overall confidence, per-field confidence, and `missingFields` written to `ai_meta` (JSONB)
- [ ] Multi-bubble context: product references spread across 2–3 separate chat messages in one conversation are correctly merged into a single draft
- [ ] `OrderAgent` drafts a short acknowledgment text alongside the structured extraction, used only if the guardrail (`US-4`) clears it
- [ ] Extraction runs on the live path (`AI-SYS-05`) and does not block the webhook response
- [ ] Accuracy measured against a labeled order-extraction test set before this story is called Done — target metric and measurement method explicitly agreed with the team, not left implicit

---

#### US-3 · Reply Suggestions for Non-Purchase Turns
`Sprint 1` | `Priority: HIGH` | `Story Points: 8`

##### 🔴 Blocks On
- `US-1`, `AI-SYS-01`

##### 🔗 Depends On — Manual/Phase-1
- **M-03** — Real-time Chat is where the draft reply must surface.
- **SYS-03** — SignalR push, so the draft appears within the existing latency envelope.

##### 📋 Implementation Notes
- Fires only when the orchestrator does **not** route to `OrderAgent`.
- Matches the customer's dominant script (Arabic/Franco/mixed).
- Never auto-sends — always requires the merchant's existing manual Send action from M-03/M-11.

##### 🟢 Enables
`US-4` — every suggestion passes through the guardrail before display.

##### ✅ Acceptance Criteria
- [ ] `CustomerReplyAgent` fires exactly when intent ∈ {inquiry, complaint, followup, unclear} — never for `purchase`
- [ ] Suggested reply matches the customer's dominant script in the conversation
- [ ] Suggestion surfaces in the existing M-03 chat view via the existing SignalR channel — no new realtime transport introduced
- [ ] Merchant can accept-as-is, edit-then-send, or ignore and type manually — sending is always the merchant's existing manual action
- [ ] `fetch_faq_templates` tool is wired only if/when M-19 (FAQ extraction) returns to scope; the agent must not fail if the tool is absent
- [ ] Suggestion generation runs through `AI-SYS-05` and does not block the live message-processing pipeline

---

#### US-4 · Guardrails Before Anything Reaches a Merchant
`Sprint 1` | `Priority: HIGHEST` | `Story Points: 5`

##### 🔴 Blocks On
- `US-2` and `US-3` output shapes — the guardrail service itself can be scaffolded in parallel, but can't be meaningfully tested until at least one agent produces real drafts.

##### 🔗 Depends On — Manual/Phase-1
- **M-14** — the product catalog is the source of truth for the price/stock cross-check.

##### 📋 Implementation Notes
- Plain C# guardrail service — **zero LLM calls in this code path**, entirely deterministic.
- Neither agent can trigger a send — that decision is always orchestrator *code*, never an agent.

##### 🟢 Enables
`US-2`'s and `US-3`'s output actually reaching a merchant safely; `US-6` (Sprint 2 stretch) reuses this exact guardrail as its gate.

##### ✅ Acceptance Criteria
- [ ] `GuardrailService` (`TagerAI.AI/Guardrails`, plain C#) checks confidence threshold, blacklist patterns, and catalog price/stock cross-check — zero LLM calls
- [ ] Confidence below threshold blocks a "clean" draft from being shown as ready-to-send; instead writes a partial draft with `missingFields` populated
- [ ] Any blacklist-pattern match (unlisted price/discount promises, delivery-date promises, refund commitments) or catalog mismatch **flags** the draft — it is never silently corrected
- [ ] Guardrail runs on every draft/suggestion from both `OrderAgent` and `CustomerReplyAgent` before persistence — no code path bypasses it
- [ ] Guardrail decisions (pass/block/flag + reason) are logged for prompt-quality review, consistent with the manual-flow plan's `AI-07` logging pattern
- [ ] Blacklist pattern list is configurable without a code deploy

---

#### US-5 · Complaints Get Prioritized Without a Special Pipeline
`Sprint 1` | `Priority: MEDIUM` | `Story Points: 3`

##### 🔴 Blocks On
- `US-1`

##### 🔗 Depends On — Manual/Phase-1
- **M-02** — the inbox sort order this affects.
- `customer_tags`/`conversation_tags` and their relation tables — **already part of the Phase-1 core DB schema** per `TagerAI_Database_Schema.md` (with `source` and `ai_confidence` columns already in place). No new table needed — just a new tag row and relation.

##### 📋 Implementation Notes
- `intent = complaint` derives an `urgent` tag with **zero extra AI calls** — reuses the classification `US-1` already produced.

##### 🟢 Enables
A calmer support queue. No downstream AI story blocks on this — it's a cheap, visible win to ship alongside `US-1`–`US-4`.

##### ✅ Acceptance Criteria
- [ ] `intent = complaint` from `OrchestratorAgent`'s existing classification automatically applies an `urgent` conversation tag — no second AI call
- [ ] Tag written with `source = 'ai'` in `conversation_tag_relations`, distinguishable from merchant-applied tags
- [ ] Urgent-tagged conversations sort above non-urgent conversations in the existing M-02 inbox list
- [ ] Merchant can remove the `urgent` tag manually; it is not silently re-applied unless a *new* complaint-intent message arrives
- [ ] Tagging happens synchronously on the live path (`AI-SYS-05`) — no separate background job needed for this story

---

## 7. Sprint 2 — Background Path + Stretch

### 7.1 Infrastructure Stories

---

#### AI-SYS-07 · Hangfire Background Job Infrastructure
`Sprint 2` | `Priority: HIGH` | `Story Points: 5`

##### 🔴 Blocks On
- `AI-SYS-02`

##### 🔗 Depends On — Manual/Phase-1
- **SYS-01** — job state persisted in Postgres.
- **SYS-18** (Background Job Processing, from the old plan) — **status unconfirmed, see Open Item #2.** If SYS-18 was already delivered, this story shrinks to "reuse existing Hangfire, add two new recurring jobs." If not, it's a from-scratch Hangfire setup. **Verify before Sprint 2 planning, not during it.**

##### 📋 Implementation Notes
- Added only now because `MerchantTasksAgent`/`MemoryAgent`'s recurring schedule and `US-6`'s undo-window timer need survive-a-restart guarantees the Sprint 1 `Channel<T>` queue can't cheaply give.
- If both `US-6` and the recurring agents get cut for time, Hangfire may never need to be added — don't build ahead of confirmed need.

##### 🟢 Enables
`US-7`, `US-8`, `US-6` (stretch).

##### ✅ Acceptance Criteria
- [ ] Recurring job schedules `MerchantTasksAgent` on order-confirm (event-triggered) and `MemoryAgent` on order-confirm + daily cron
- [ ] Job state persisted in Postgres — survives a service restart (reuses existing Hangfire storage if `SYS-18` already exists)
- [ ] Failed jobs retry with backoff, consistent with the existing manual-flow job pattern where one exists
- [ ] Job dashboard accessible admin-only, per the `SYS-18` pattern in the manual-flow plan
- [ ] Undo-window timer (5-minute delayed job) scaffolded and ready for `US-6`, even if `US-6` itself ends up cut

---

#### AI-SYS-08 · Schema Migrations — conversation_summaries + customer_insights
`Sprint 2` | `Priority: HIGH` | `Story Points: 3`

##### 🔴 Blocks On
- `AI-SYS-02`

##### 🔗 Depends On — Manual/Phase-1
- **SYS-01**, **M-07** (Customer Profiles — `customer_insights` extends this), **M-02/M-03** (Conversations — `conversation_summaries` extends this).

##### 📋 Implementation Notes
- Shapes below are a **starting proposal per v5 §6** — refine once `MemoryAgent`'s actual output is being built, don't treat as final.
- `customer_insights` is `UNIQUE(tenant_id, customer_id, insight_key)`, upserted per key.

##### 🟢 Enables
`US-7`, `US-8`.

##### ✅ Acceptance Criteria
- [ ] `conversation_summaries` table created: `id`, `tenant_id`, `conversation_id` FK, `summary TEXT`, `updated_at`
- [ ] `customer_insights` table created: `id`, `tenant_id`, `customer_id` FK, `insight_key VARCHAR(100)`, `insight_value TEXT`, `confidence DECIMAL(4,3)`, `created_at`, `updated_at`, `UNIQUE(tenant_id, customer_id, insight_key)`
- [ ] `ConversationSummaryRepository` and `CustomerInsightRepository` added in `TagerAI.DAL`, sitting next to the existing Message/Conversation/Customer repos
- [ ] Both tables follow the Tier-1 (timestamps-only) audit standard — no `created_by`/`updated_by`, since these rows are always AI-sourced

---

### 7.2 User Stories

---

#### US-7 · Behavioral Tags and Customer Preferences
`Sprint 2` | `Priority: HIGH` | `Story Points: 5`

##### 🔴 Blocks On
- `AI-SYS-07`, `AI-SYS-08`, `AI-SYS-01`

##### 🔗 Depends On — Manual/Phase-1
- **M-07** — the write target.
- `customer_tags`/`customer_tag_relations` — already carry a `source: manual|ai` column in the Phase-1 schema, so no new tag-schema work is needed.

##### 📋 Implementation Notes
- `MerchantTasksAgent` runs on order-confirm, **not per message**.
- Uses `get_customer_history` tool (read-only).
- Output: tags → `customer_tag_relations` (`source='ai'`); preference facts → `customer_insights`. **The LLM call produces data, `AiInsightsOrchestrator` decides to persist it — never the reverse.** The agent itself never writes.

##### 🟢 Enables
A richer CRM panel (M-06-equivalent), if/when that UI work is scheduled. No other AI story blocks on this.

##### ✅ Acceptance Criteria
- [ ] `MerchantTasksAgent` triggers on order-confirm (event, not per-message) via `AI-SYS-07`
- [ ] Agent reads via `get_customer_history` only — read-only, tenant-scoped, zero direct DB writes from the agent
- [ ] `AiInsightsOrchestrator` (BLL) persists returned tags into `customer_tag_relations` with `source='ai'`, and preference facts into `customer_insights` (upsert per `insight_key`, e.g. `preferred_size` → `"M"`)
- [ ] Never overwrites a merchant-set field or tag — AI writes are structurally confined to `source='ai'` rows / AI-managed insight keys
- [ ] AI-applied tags are visually distinguishable from manual tags wherever tags are rendered
- [ ] One DB commit per `MerchantTasksAgent` run via the normal Repository/UoW pattern — no partial-write states

---

#### US-8 · Conversation Memory Without an External Store
`Sprint 2` | `Priority: MEDIUM` | `Story Points: 5`

##### 🔴 Blocks On
- `AI-SYS-07`, `AI-SYS-08`, `AI-SYS-01`

##### 🔗 Depends On — Manual/Phase-1
- **M-02/M-03** — Messages/Conversations are the source data for summarization.
- **SYS-01** — tenant scoping.

##### 📋 Implementation Notes
- **Deliberately not** using Azure AI Foundry's native agent memory store (still preview as of this plan) — TagerAI owns its own `conversation_summaries` table instead. This is an intentional trade-off (control over data/architecture vs. depending on a preview-tier external service for something durable) that the team should be able to explain if asked "why not Foundry memory?" — not something to silently re-litigate later.
- Uses `get_conversation_messages` tool (optionally `sinceDate`).
- Triggered on order-confirm and daily — **never** on the live path.

##### 🟢 Enables
Better long-conversation context for `OrderAgent`/`CustomerReplyAgent`, as **optional extra context** — not a replacement for their existing last-N-messages window.

##### ✅ Acceptance Criteria
- [ ] `MemoryAgent` triggers on order-confirm and on a daily schedule via `AI-SYS-07` — never on the live message-processing path
- [ ] Agent reads via `get_conversation_messages` only — read-only, tenant-scoped
- [ ] `AiMemoryOrchestrator` (BLL) persists the returned summary into `conversation_summaries`, one commit per run
- [ ] Summary is available as optional extra context injected into `OrderAgent`/`CustomerReplyAgent` prompts — additive to, not a replacement for, their existing last-10-message context window (v5 §1.12)
- [ ] The decision **not** to use Foundry's native memory store is documented in code/README, with the reasoning, so it doesn't get silently revisited
- [ ] `conversation_summaries` shape validated against at least one real long-running conversation before Sprint 2 close; schema refined if the agent's actual output doesn't fit cleanly

---

#### US-6 · Auto-send for High-Confidence Orders (STRETCH — cut first)
`Sprint 2` | `Priority: LOW (stretch)` | `Story Points: 8`

##### 🔴 Blocks On
- `US-2` (extraction + confidence must exist and be trustworthy), `US-4` (guardrail is the gate), `AI-SYS-04` (`undo_deadline`/`auto_send_status` columns), `AI-SYS-07` (undo-window delayed job)

##### 🔗 Depends On — Manual/Phase-1
- **M-11** — Order Confirmation manual-send flow is being **extended, not replaced**.
- **SYS-07** — the `ai_auto_send` flag already exists in `FeatureKeys.cs` and defaults to `off`.

##### 📋 Implementation Notes
- Fires only when confidence ≥0.90 on all critical fields **AND** intent=purchase **AND** no missing fields **AND** the tenant's `ai_auto_send` flag is on.
- Sends via the **existing** draft-send-via-template function from `M-11` — manual and automatic paths converge on the same function, not a parallel one.
- Writes `undo_deadline`, schedules one delayed job to finalize at +5 minutes unless reverted.
- **This is the first story cut if Sprint 2 runs short** — per v5 §4/§5, treat everything else in this sprint as higher priority.

##### 🟢 Enables
The "supervised autonomous" milestone equivalent to the manual-flow plan's `AI-08`/`AI-11`, built on this new agent architecture instead.

##### ✅ Acceptance Criteria
- [ ] Auto-send fires only when **all** of: confidence ≥0.90 on every critical field, intent=purchase, zero `missingFields`, and tenant's `ai_auto_send` flag is `on` (default `off`, opt-in only)
- [ ] Send path reuses the exact same function `M-11` uses for manual sends — no parallel/duplicate send code path
- [ ] `undo_deadline` (now + 5 minutes) written at auto-send time; `auto_send_status` reflects pending/finalized/reverted
- [ ] Merchant can undo within the 5-minute window; after that, the delayed job finalizes automatically
- [ ] Every auto-sent action logged with full confidence scores and message content for audit, consistent with the manual-flow plan's `AI-08` audit-log AC
- [ ] Merchant can disable `ai_auto_send` at any time, immediately reverting future orders to the manual-review path; behavior for orders already mid-undo-window when the flag flips is explicitly documented, not left ambiguous

---

## 8. Team Ownership / Workstreams

| Workstream | Owns | Sprint 1 Stories | Sprint 2 Stories |
|---|---|---|---|
| **1. Provider & orchestrator** | Stateless Foundry client wiring, `OrchestratorAgent`, guardrail service, project/CI scaffolding | `AI-SYS-01`, `AI-SYS-02`, `US-1`, `US-4` | — |
| **2. Order extraction** | `OrderAgent`, `search_active_products`, embeddings, `product_embeddings` schema | `AI-SYS-04`, `US-2` | — |
| **3. Reply & inbox surface** | `CustomerReplyAgent`, urgent-tag inbox sort, order-draft upsert + confidence UI | `AI-SYS-05`, `US-3`, `US-5` | — |
| **4. Dev experience** | Aspire AppHost, DevUI | `AI-SYS-03`, `AI-SYS-06` | — |
| **5. Background agents** | `MerchantTasksAgent`, `MemoryAgent`, `conversation_summaries`/`customer_insights` | — | `AI-SYS-07`, `AI-SYS-08`, `US-7`, `US-8` |
| **6. Stretch** | Auto-send + undo-window job — cut first if time is short | — | `US-6` |

**If only 3 people:** merge Workstream 4 into whichever of 1–3 finishes first; fold Workstream 6 into whichever team is free once Workstream 5 lands.

---

## 9. Open Items & Risks (carried forward + new)

| # | Item | Why it matters | Owner action |
|---|---|---|---|
| 1 | `order_drafts` table (with `Items` array) referenced throughout v5 does not appear in `TagerAI_Database_Schema.md` v1.0 | `US-2` and `AI-SYS-04` can't be scoped accurately until this is resolved | Confirm with whoever owns the current schema whether this table exists in a later revision, or needs to be created fresh |
| 2 | `SYS-18` (Hangfire) status is unconfirmed — listed as Phase-2 scope in the old plan, not in the delivered Phase-1 Sprint 0–3 list | `AI-SYS-07` is either "extend" or "build from scratch" — very different sizing | Confirm before Sprint 2 planning |
| 3 | GPT-4o-mini exact deployment type/version on the Poland Central resource | Standard retired March 2026; Global Standard retires October 2026 | Confirm and document under `AI-SYS-01`, before agent code merges |
| 4 | pgvector allow-listing on the actual Postgres host | Azure Database for PostgreSQL Flexible Server needs this via server parameters, not just `CREATE EXTENSION` | Verify with infra owner under `AI-SYS-04`, before scheduling embeddings work |
| 5 | Embedding-generation library choice: MEAI `IEmbeddingGenerator` vs. Semantic Kernel connector | Affects `PgVectorEmbeddingService` implementation in `US-2`/`AI-SYS-04` | Decide as a team before that code is written |
| 6 | 50-conversation Egyptian Arabic/Franco test dataset — does it actually exist? | `US-1`'s 85%-accuracy AC is unverifiable without it | Confirm/locate before Sprint 1 planning; if missing, budget time to (re)collect it |
| 7 | `conversation_summaries` shape is a starting proposal only | Refine once `MemoryAgent`'s real output is seen | Revisit at Sprint 2 mid-point, not just at kickoff |
| 8 | Sprint 1 totals 26 infra + 34 user-story points = 60 points | Likely too much for one 2-week sprint at typical velocity (~25–30 pts/2 weeks per the manual-flow plan's own assumption) | Either lengthen Sprint 1, split it, or trim scope in planning — flagged here so it isn't discovered mid-sprint |
| 9 | Naming collision risk: `OrchestratorAgent` (AI) vs. `AiMessageOrchestrator` (BLL) | Easy to conflate in code review and stand-ups | Agree on the distinction explicitly before Sprint 1 starts (v5 §1.4) |

---

## 10. Dependency Graph

```
Phase 1 (already shipped)
  SYS-01, SYS-03(+SignalR), SYS-05, SYS-07, M-02, M-03, M-07, M-09, M-10, M-11, M-14, M-21
         │
         ▼
AI-SYS-02 (project scaffold) ──► AI-SYS-01 (provider/DI) ──► AI-SYS-03 (Aspire) ──► AI-SYS-06 (DevUI)
         │                              │
         ▼                              ▼
AI-SYS-04 (schema: ai_meta,      AI-SYS-05 (live trigger:
  product_embeddings)              BackgroundService+Channel<T>)
         │                              │
         └──────────────┬───────────────┘
                         ▼
                  US-1 (Orchestrator/intent)
                    ├──► US-2 (OrderAgent) ──► US-4 (Guardrails) ──┐
                    ├──► US-3 (CustomerReplyAgent) ──► US-4 ───────┤
                    └──► US-5 (urgent tag)                         │
                                                                    ▼
                                                    Sprint 2: AI-SYS-07 (Hangfire)
                                                    + AI-SYS-08 (summaries/insights schema)
                                                                    │
                                        ┌───────────────────────────┼───────────────────────────┐
                                        ▼                           ▼                           ▼
                                  US-7 (MerchantTasksAgent)   US-8 (MemoryAgent)         US-6 (Auto-send, STRETCH)
                                  depends on M-07                depends on M-02/M-03      depends on US-2 + US-4 + M-11
```

---

## 11. Story Point Summary

| Sprint | Infra Points | User-Story Points | Sprint Total |
|---|---|---|---|
| **Sprint 1** | `AI-SYS-01`:5 + `AI-SYS-02`:3 + `AI-SYS-03`:5 + `AI-SYS-04`:5 + `AI-SYS-05`:5 + `AI-SYS-06`:3 = **26** | `US-1`:5 + `US-2`:13 + `US-3`:8 + `US-4`:5 + `US-5`:3 = **34** | **60** |
| **Sprint 2 (core)** | `AI-SYS-07`:5 + `AI-SYS-08`:3 = **8** | `US-7`:5 + `US-8`:5 = **10** | **18** |
| **Sprint 2 (+ stretch)** | — | `US-6`:8 | **+8 → 26** |

> **Velocity caveat:** the manual-flow plan assumed ~25–30 points per 2-week sprint. Sprint 1 here comes in at 60 — roughly double. Either treat "Sprint 1" as a longer iteration (3–4 weeks), split it into two, or trim scope (`AI-SYS-03`/`AI-SYS-06` dev-experience stories are the easiest candidates to defer, since nothing else blocks on them). Decide explicitly in planning — don't let it surface as a mid-sprint surprise. This is flagged again here on purpose, matching Open Item #8.

---

*Document version 1.0 — TagerAI AI System Sprint Backlog*
*Source: `TagerAI_AI_Implementation_Plan_v5_FINAL.md`, cross-referenced against `TagerAI_Implementation_Plan.md` v2.0 and `TagerAI_Database_Schema.md` v1.0*
