# TagerAI — AI System Final Implementation Plan (v5.0)
**Supersedes:** v2.0 (Agent Framework corrections) and `TagerAI_AI_Vision_Architecture_v4.md`
**Provider:** Azure OpenAI-compatible endpoint (Poland Central resource — Foundry-kind resource is fine, but called statelessly)


## 1. Architecture

### 1.1 Live path — fires per inbound message

`OrchestratorAgent` (cheap, classification-only) → branches to exactly one of:
- `OrderAgent` — purchase-like intent; extracts items via `search_active_products`, drafts its own short acknowledgment
- `CustomerReplyAgent` — everything else; drafts a reply only

Both converge into the **guardrail service** (plain C#, no LLM): confidence threshold, blacklist patterns, catalog price/stock cross-check. Neither agent can trigger a send — that decision is always orchestrator code.

The orchestrator then gates: confidence ≥0.90 AND intent = purchase AND no missing fields AND the tenant's `ai_auto_send` flag is on → sends immediately via the **existing draft-send-via-template function**, writes `undo_deadline`, schedules one delayed job to finalize at +5 minutes unless reverted. Otherwise → upserts the conversation's `OrderDraft`, pushes the existing SignalR inbox notification, and waits for the merchant's existing Send action — same function, manual path.


### 1.12The Context & Session Strategy Analysis
By managing the session locally, we maintain complete control over our data and architecture. Here is how this will work inside the TagerAI.BLL orchestrators:

The Initialization Hit (Cache Miss): When a customer sends a DM, the AiMessageOrchestrator checks Redis (or IDistributedCache) for an active session keyed to that conversation_id. If it doesn't exist, it performs a heavy database read:

Pulls the last 10 messages from the messages table.

Pulls the CRM summary from customers and customer_insights.

Pulls the last 3 orders from the orders table.

Formats this into a structured system prompt/context block.

The ChatHistory Object: It loads this rich context into a standard Microsoft.Extensions.AI.ChatHistory object.

The Session Cache (TTL): This ChatHistory object is then cached in Redis with a Time-To-Live (TTL) of, say, 10 to 15 minutes.

Subsequent Hits (Cache Hit): If the customer sends three messages in a row ("I want this", "in black", "size M"), the webhook orchestrator simply pulls the existing ChatHistory from the cache, appends the new message, runs the AI, and updates the cache. This drastically reduces database I/O and latency during active chatting.


### 1.2 Background path — never blocks the live response

Triggered on order-confirm or daily schedule, independently:
- `MerchantTasksAgent` — behavioral tagging + customer preference extraction
- `MemoryAgent` — conversation summarization, your own long-term-memory equivalent

**How the write actually happens:** neither agent writes anything itself — same rule as the live path. Each agent returns structured output (tags + preference facts, or a summary string) to its own BLL orchestrator (`AiInsightsOrchestrator` for `MerchantTasksAgent`, `AiMemoryOrchestrator` for `MemoryAgent`), which persists it through the normal Repository/UoW pattern, one commit per run, same as every other write in this system. `MerchantTasksAgent`'s output lands in `customer_tag_relations` (existing table, `source='ai'`) for tags and a new `customer_insights` table for preference facts like "usually orders size M." `MemoryAgent`'s output lands in the new `conversation_summaries` table. The distinction is: the LLM call produces data, the orchestrator decides to persist it — never the reverse.

### 1.3 Provider & model layer
`Microsoft.Extensions.AI`'s `IChatClient` is the real provider-agnostic layer under `AIAgent`. Each agent takes its own keyed `IChatClient` via DI — swapping one agent's model later is a registration change. All agents stay on GPT-4o-mini for these two sprints; confirm the exact deployment type/version now given GPT-4o-mini Standard retired March 2026 (Global Standard retires October 2026 — after your deadline, not an immediate blocker, but don't leave it unverified).

### 1.4 Tools

Every tool is read-only and tenant-scoped. No tool ever writes data or sends a message — that stays orchestrator code, always.

| Tool | Resolves | Used by |
|---|---|---|
| `search_active_products` | `query, size?, color?` → candidate `ProductId`/`ProductVariantId`; an exact SQL filter (not the embedding) picks the final `SizeStockId` | `OrderAgent` |
| `get_customer_history` | `customerId` → past orders, existing tags/insights | `MerchantTasksAgent` |
| `get_conversation_messages` | `conversationId, sinceDate?` → message history | `MemoryAgent` |
| `fetch_faq_templates` *(optional, only if M-19 returns)* | `topic` → saved template replies | `CustomerReplyAgent` |

`OrchestratorAgent` has no tools — classification only.

**Naming note:** `OrchestratorAgent` (the AI classification agent) and the BLL orchestrator that calls it (`AiMessageOrchestrator` — branches, guardrails, persists, sends) are two different things. Keep the names distinct in code and in conversation — agree on this before Sprint 1 starts.

### 1.5 Background job infrastructure
No Hangfire in Sprint 1 — the live trigger runs on a `BackgroundService` + `Channel<T>`, acceptable because the message is already durably saved before this fires (a lost in-memory job means a missed suggestion, not lost data). Hangfire is added only when `MerchantTasksAgent`/`MemoryAgent`'s recurring schedule or AI-08's undo-window timer is actually being built — both need survive-a-restart guarantees a hand-rolled queue can't give cheaply. If both get cut for time, Hangfire may never need to be added.

---

## 2. Data / schema — final

| Table | Change | Notes |
|---|---|---|
| `order_drafts` | `ADD source VARCHAR(20) DEFAULT 'manual'`, `ADD ai_meta JSONB NULL` | One row per conversation, always — unconditional upsert on `conversation_id`. On order confirm: `Items` resets to `[]`, `source`/`ai_meta` reset to defaults |
| `product_embeddings` (new) | `id`, `tenant_id`, `product_variant_id` FK, `embedding vector(1536)`, `updated_at` | Embedded text: name + description + category + variant color. One embedding per variant — size/stock is resolved by an exact SQL filter afterward, never asked of the embedding |
| `conversation_summaries` (new) | `id`, `tenant_id`, `conversation_id` FK, `summary TEXT`, `updated_at` | `MemoryAgent`'s output — your own memory equivalent |
| `customer_insights` (new) | `id`, `tenant_id`, `customer_id` FK, `insight_key VARCHAR(100)`, `insight_value TEXT`, `confidence DECIMAL(4,3)`, `created_at`, `updated_at` | `MerchantTasksAgent`'s preference facts (e.g. `preferred_size` → `"M"`). Always AI-sourced — unlike tags, there's no manual variant to protect. `UNIQUE(tenant_id, customer_id, insight_key)`, upserted per key |
| `orders` | `ADD undo_deadline TIMESTAMPTZ NULL`, `ADD auto_send_status VARCHAR NULL` | AI-08 stretch only |
| `tenant_features` | Confirm seeded | `ai_order_extraction=on`, `ai_reply_suggestions=on`, `ai_auto_send=off` |
| **Not building** | `workflow_checkpoints`, `tool_approval_requests`, `foundry_thread_id`, `prompts` table | No mid-run pause anywhere; prompts stay in resource files behind `IPromptProvider` |
| **Open, verify before scheduling embeddings work** | pgvector allow-listing on your Postgres host | Azure Database for PostgreSQL Flexible Server needs this enabled via server parameters, not just `CREATE EXTENSION` |

---

## 3. User stories

### Live path

**US-1 — Fast intent routing**
*As the platform, I want every inbound message classified by a cheap, low-latency agent, so that the right downstream agent handles it without adding noticeable delay to the merchant's real-time inbox.*
- AC: classification completes fast enough that end-to-end reply suggestion still lands within the existing ~4s target
- AC: output is one of a fixed intent set (purchase, inquiry, complaint, followup, unclear), never free text
- AC: validated against the 50-conversation Arabic/Franco test set at ≥85% accuracy before anything downstream depends on it

**US-2 — Order extraction with catalog resolution**
*As a merchant, I want purchase-intent messages turned into a structured, confidence-scored draft with real catalog IDs, so that I can review and send an order without retyping anything from the conversation.*
- AC: `OrderAgent` resolves each mentioned product to `ProductId`/`ProductVariantId`/`SizeStockId` via `search_active_products`
- AC: size/stock filtering is exact (SQL), never semantic
- AC: output maps directly into the existing `OrderDraft.Items` shape — no new fields on that array
- AC: overall and per-field confidence, plus any missing fields, land in `ai_meta`

**US-3 — Reply suggestions for non-purchase turns**
*As a merchant, I want a ready-to-send reply draft for inquiries, complaints, and follow-ups, so that I can respond quickly without typing from scratch, in the customer's own script.*
- AC: `CustomerReplyAgent` fires only when the orchestrator doesn't route to `OrderAgent`
- AC: matches the customer's dominant script (Arabic/Franco/mixed)
- AC: never auto-sends — always requires the merchant's existing Send action

**US-4 — Guardrails before anything reaches a merchant**
*As a merchant, I want every AI-generated draft checked against my real catalog and a safety blacklist before I see it, so that I never get shown a price or promise the AI invented.*
- AC: confidence below threshold blocks a clean draft, writes a partial one with `missingFields` populated instead
- AC: any blacklist-pattern match or catalog mismatch flags the draft, never silently corrects it
- AC: entirely deterministic code — no LLM call in this step

**US-5 — Complaints get prioritized without a special pipeline**
*As a merchant, I want complaint conversations to visibly jump the queue, so that I never miss an upset customer, without needing a separate escalation system.*
- AC: intent = `complaint` derives an `urgent` tag with zero extra AI calls
- AC: urgent-tagged conversations sort above others in the existing inbox

**US-6 — Auto-send for high-confidence orders (stretch)**
*As a merchant who's built trust in the system, I want fully confident, well-formed orders confirmed automatically, so that I don't have to manually approve every single one.*
- AC: fires only when confidence ≥0.90 on all critical fields, intent is purchase, no missing fields, and I've explicitly turned the feature on
- AC: I can undo within 5 minutes; after that it finalizes automatically
- AC: every auto-sent action is logged with confidence scores and full message content

### Background path

**US-7 — Behavioral tags and customer preferences**
*As a merchant, I want the system to notice patterns like "usually orders size M" or "asks about discounts often" without me tagging anything by hand, so that I understand my customers faster.*
- AC: `MerchantTasksAgent` runs on order-confirm, not per message
- AC: never overwrites a field the merchant set manually
- AC: distinguishes AI-applied tags from manual ones in the UI

**US-8 — Conversation memory without an external store**
*As the platform, I want a running summary of long or resumed conversations kept in our own database, so that agents have useful context on returning customers without depending on an external, still-preview memory service.*
- AC: `MemoryAgent` writes to `conversation_summaries`, tenant-scoped like everything else
- AC: triggered on order-confirm and daily, never on the live message path
- AC: summary is available as optional extra context for `OrderAgent`/`CustomerReplyAgent`, not a replacement for the last-N-messages context they already use

---

## 4. Task breakdown — team of 3–5

| Workstream | Owns | Stories |
|---|---|---|
| **1. Provider & orchestrator** | Stateless client wiring on the Poland Central resource, `OrchestratorAgent`, guardrail service | US-1, US-4 |
| **2. Order extraction** | `OrderAgent`, `search_active_products` tool, embeddings, `product_embeddings` table | US-2 |
| **3. Reply & inbox surface** | `CustomerReplyAgent`, urgent-tag inbox sort, `OrderDraft` upsert + confidence UI on the existing draft screen | US-3, US-4, US-5 |
| **4. Background agents (Sprint 2)** | `MerchantTasksAgent`, `MemoryAgent`, `conversation_summaries` table | US-7, US-8 |
| **5. Stretch (Sprint 2, cut first if needed)** | AI-08 auto-send, undo-window job | US-6 |

**If only 3 people:** merge Workstream 4 into whichever of 1–3 finishes first; Workstream 5 only if there's real slack.

## 5. Two-sprint schedule

- **Sprint 1:** Workstreams 1–3 — the full live path from message to a reviewable draft or reply
- **Sprint 2:** Workstream 4, then Workstream 5 in priority order until time runs out

## 6. Open items carried forward

- Confirm current GPT-4o-mini deployment type/version on the Poland Central resource
- Confirm pgvector allow-listing on your actual Postgres host
- `conversation_summaries` shape above is a starting proposal — refine once `MemoryAgent`'s actual output is being built

---

## 7. Project structure

**New project: `TagerAI.AI`** — a separate class library holding every SDK-touching piece (agents, tools, guardrails, embeddings, provider, prompts). It references `TagerAI.DAL` + `TagerAI.Common` directly (tools wrap repositories, same as BLL orchestrators do). `TagerAI.BLL` then references `TagerAI.AI` on top of its existing references, so the reference chain stays a clean, acyclic `Common ← DAL ← AI ← BLL ← API`. The three AI orchestrators (`AiMessageOrchestrator`, `AiInsightsOrchestrator`, `AiMemoryOrchestrator`) stay in `TagerAI.BLL/Orchestrators` alongside your existing orchestrators — they're the ones doing persistence, which is a BLL concern, not an AI-SDK concern.

**One task to add to Workstream 1:** add `TagerAI.AI` to the GitHub Actions build/test pipeline — it won't be picked up automatically.

```
TagerAI.Common/
├── Config/
│   └── AiProviderOptions.cs          # endpoint, key, deployment names — bound from Secrets Manager
└── Constants/
    └── AiIntents.cs                  # shared enum: Purchase, Inquiry, Complaint, Followup, Unclear

TagerAI.DAL/
├── Data/Models/
│   ├── OrderDraft.cs                 # existing — extended with Source, AiMeta
│   ├── ProductEmbedding.cs           # new
│   ├── ConversationSummary.cs        # new
│   └── CustomerInsight.cs            # new
├── Migrations/
│   ├── <ts>_AddAiFieldsToOrderDraftAndOrders.cs
│   ├── <ts>_AddProductEmbeddings.cs
│   ├── <ts>_AddConversationSummaries.cs
│   └── <ts>_AddCustomerInsights.cs
└── Repositories/
    ├── Catalog/
    │   └── ProductEmbeddingRepository.cs
    └── Messaging/
        ├── ConversationSummaryRepository.cs   # sits next to existing Message/Conversation repos
        └── CustomerInsightRepository.cs

TagerAI.AI/                             # NEW PROJECT — references TagerAI.DAL + TagerAI.Common only
├── Agents/
│   ├── OrchestratorAgent.cs
│   ├── OrderAgent.cs
│   ├── CustomerReplyAgent.cs
│   ├── MerchantTasksAgent.cs
│   └── MemoryAgent.cs
├── Tools/
│   ├── SearchActiveProductsTool.cs
│   ├── GetCustomerHistoryTool.cs
│   └── GetConversationMessagesTool.cs
├── Guardrails/
│   └── GuardrailService.cs
├── Embeddings/
│   ├── IEmbeddingService.cs
│   └── PgVectorEmbeddingService.cs
├── Providers/
│   └── AzureOpenAiProviderFactory.cs
└── Prompts/
    ├── IPromptProvider.cs
    ├── ResourcePromptProvider.cs
    └── Resources/
        ├── orchestrator.prompt.txt
        ├── order-agent.prompt.txt
        ├── customer-reply-agent.prompt.txt
        ├── merchant-tasks-agent.prompt.txt
        └── memory-agent.prompt.txt

TagerAI.BLL/                            # references TagerAI.AI, in addition to DAL/Common as before
└── Orchestrators/
    ├── AiMessageOrchestrator.cs        # live path: OrchestratorAgent → branch → guardrail → persist/send
    ├── AiInsightsOrchestrator.cs       # NEW — calls MerchantTasksAgent, writes tags + customer_insights
    ├── AiMemoryOrchestrator.cs         # NEW — calls MemoryAgent, writes conversation_summaries
    └── (existing OrderOrchestrator, CatalogOrchestrator, etc. — unchanged)

TagerAI.API/
├── BackgroundServices/
│   └── AiMessageProcessingService.cs  # BackgroundService + Channel<T>, Sprint 1's live trigger — no Hangfire yet
├── Controllers/
│   └── (existing OrderDraft/Conversation controllers, unchanged — AI just populates rows they already expose)
└── Extensions/
    └── AiServiceCollectionExtensions.cs  # AddTagerAiServices() DI registration, keyed IChatClient per agent
```
