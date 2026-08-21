# Tager AI — Implementation Plan
## 3-Phase Approach: Manual → AI Assistant → AI Autonomous

**Version:** 2.0 | **Date:** May 2026
**Total Stories:** 36 User Stories + 7 System Stories
**Approach:** Each phase delivers a shippable, testable product. AI is layered on top of a working manual foundation.

> **What changed from v1.0:** SYS-04 (Real-time Communication Infrastructure) has been dissolved. SignalR Hub setup is now part of SYS-03 (Instagram API Integration) — real-time push is a natural extension of message ingestion, not a separate infrastructure story. All downstream dependencies on SYS-04 now reference SYS-03. WAIT POINTS renamed to Implementation Notes throughout. Story Points section added.

---

## Reading Guide

| Symbol | Meaning |
|--------|---------|
| 🔴 **BLOCKS ON** | This story cannot start until the listed story is fully complete |
| 📋 **IMPLEMENTATION NOTES** | Decisions, constraints, and ordering rules that must be resolved before or during this story |
| 🟢 **ENABLES** | Stories that become unblocked when this story is done |
| ✅ **AC** | Acceptance Criteria — the definition of done |

---

## Story Points — Fibonacci Scale

Story points measure **relative effort and complexity**, not hours. The team calibrates once in Sprint 0 using a reference story (recommend: M-01 = 8 points as the baseline).

| Points | Meaning | Examples in this plan |
|--------|---------|----------------------|
| **1** | Trivial — config change or tiny UI tweak | — |
| **2** | Very small — isolated, well-understood | — |
| **3** | Small — straightforward, one concern | M-03, M-10, M-11, AD-01 |
| **5** | Medium — a few moving parts, some unknowns | M-02, M-07, SYS-05, SYS-07 |
| **8** | Large — multiple components, cross-layer work | SYS-02, SYS-10, SYS-18, M-01, M-14 |
| **13** | Very large — consider splitting if possible | SYS-01, SYS-03, AI-02 |

> **Team note:** Never assign points alone. Points are decided by the whole team using planning poker. If two engineers disagree by more than one Fibonacci step, discuss before voting again.

---

## Source Comparison — What Each File Contributed

| Source File | Role | Key Contribution |
|-------------|------|-----------------|
| `tager-ai-implementation-plan.md` | Primary reference | Full story detail, AC, dependency graph, sprint allocation |
| `systemStories.txt` | Architecture decision | Final 7-story system architecture (removed SYS-04, defined phases for each system story) |
| `User_Stories.md` | Persona validation | Original user intent behind each story — used to catch AC drift |
| `DetailsStories.py` | Presentation layer | Visual formatting reference — no new business content |

**Decision taken:** `tager-ai-implementation-plan.md` is the base. `systemStories.txt` overrides on system story phase allocation and SYS-04 removal. `User_Stories.md` validates that no AC has drifted from original merchant intent.

---

## Dependency Map Overview

```
SYS-01 ──► SYS-02 ──► M-01 ──► M-02 ──► M-03
   │                    │        │
   │                    │        └──► M-04 ──► AI-04
   │                    └──► M-07 ──► M-06
   │                    └──► M-14 ──► M-10 ──► M-09 ──► M-11 ──► M-08
   │
SYS-03 (includes SignalR) ───────────────────► M-02, M-03 (real-time)
SYS-05 ──────────────────────────────────────► (All — devops)
SYS-07 ──────────────────────────────────────► (All AI feature flags)
SYS-10 ──► AI-01 ──► AI-11 ──► AI-07 ──► AI-02 ──► AI-05 ──► AI-08
                                          └──► AI-06
                                          └──► AI-03 ──► AI-09
                                          └──► AI-04 ──► AI-10
SYS-18 ──► AI-03, AI-04, AI-09, AI-10, M-16, M-19
```

> **Note on SYS-03:** SignalR Hub setup is included in SYS-03's acceptance criteria. Real-time inbox push is triggered by webhook message receipt — the two are naturally co-located in the same service boundary.

---

---

# ═══════════════════════════════════════
# PHASE 1 — Manual Core Platform
# ═══════════════════════════════════════

**Duration:** 4 Weeks (Sprint 0–3)
**Goal:** Functional end-to-end workflow without any AI. Merchant can receive messages, create orders, manage customers, and export to shipping.
**Definition of Done for Phase 1:** A merchant can register, connect Instagram, receive DMs, create orders manually, and export a CSV.

---

## SYSTEM STORIES — Phase 1

---

### SYS-01 · Multi-tenant Database Architecture
`Sprint 0` | `Priority: HIGHEST` | `Story Points: 13`

**Role:** Foundation for the entire platform. Nothing can be built without this.

#### 🔴 BLOCKS ON
- Nothing — this is the root dependency.

#### 📋 IMPLEMENTATION NOTES
- Schema design must be reviewed and signed off before first migration runs.
- `TenantId` column strategy must be decided before any other table is created: row-level isolation (recommended for simplicity at MVP scale) vs schema-per-tenant. **Decision must be made in Sprint 0 Day 1.**
- Migration tooling (EF Core Migrations) must be configured before any entity is committed.
- ERD from the SRS must be the single source of truth — entities: Tenants, Users, Customers, Conversations, Messages, Orders, Products, Tags, AuditLogs.

#### 🟢 ENABLES
All stories. Directly enables: M-01, M-07, M-14, SYS-02, AD-01.

#### ✅ Acceptance Criteria
- [ ] Tenants table created with unique tenant ID per merchant
- [ ] All entities (Users, Customers, Conversations, Messages, Orders, Products) include `TenantId` column with foreign key constraint
- [ ] Row-level isolation enforced at repository/query layer via EF Core global query filters — no cross-tenant data leak possible
- [ ] Migration system configured and first baseline migration applied cleanly
- [ ] Seeder creates test tenant + test admin for local dev
- [ ] Query performance validated: tenant-scoped queries use composite index on `(TenantId, CreatedAt)`
- [ ] ERD diagram committed to `/docs/erd.md` in the repository

---

### SYS-02 · Authentication & Authorization System
`Sprint 0` | `Priority: HIGHEST` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **SYS-01** — Users table must exist.

#### 📋 IMPLEMENTATION NOTES
- JWT secret key management strategy must be decided: environment variable (dev) vs AWS Secrets Manager (prod). Both paths configured before implementation.
- Role enum must be finalized before roles middleware is built: `Owner` | `SupportAgent` | `SocialMediaManager` (per SRS Section 2.2).
- Refresh token rotation: each use of a refresh token issues a new one and invalidates the old one.

#### 🟢 ENABLES
M-01, AD-01.

#### ✅ Acceptance Criteria
- [ ] JWT token generated on successful login with correct claims: `userId`, `tenantId`, `role`
- [ ] Token validated on every protected endpoint — invalid/expired token returns 401
- [ ] Role-based access control: Merchant cannot reach admin endpoints; roles enforced server-side via `[Authorize(Roles=...)]`
- [ ] Refresh token mechanism: 30-day expiry, rotation on use, stored in DB, revocable
- [ ] Password hashed with bcrypt (minimum 12 rounds)
- [ ] Password reset flow: email → time-limited token (30 min) → new password
- [ ] Account lockout after 5 failed login attempts (threshold configurable in settings)

---

### SYS-03 · Instagram Graph API Integration + Real-time Hub
`Sprint 0–1` | `Priority: HIGHEST` | `Story Points: 13`

> **v2.0 change:** SignalR Hub setup has been absorbed into this story. Real-time push to the frontend is triggered by webhook message receipt — they belong in the same service boundary. SYS-04 is removed.

#### 🔴 BLOCKS ON
- **SYS-01** — Conversations and Messages tables must exist.
- **Meta Developer App** must be created and Business Verification completed before any webhook can be registered. **This is an external dependency with 3–10 business day wait — start on Day 1 of Sprint 0.**

#### 📋 IMPLEMENTATION NOTES
- **External wait:** Meta Business Verification approval. Development proceeds with mock webhook payloads while waiting — build a `MockWebhookController` that simulates Instagram DM events for local testing.
- Webhook endpoint must be publicly reachable (ngrok in dev, Beanstalk URL in staging) before Meta verification can complete.
- Instagram permissions `instagram_manage_messages` and `pages_messaging` must be approved.
- Rate limit strategy (429 handling, exponential backoff) must be designed before going live.
- **SignalR decision:** Use ASP.NET Core SignalR (native .NET, no extra library). Redis backplane required if > 1 backend instance. For Sprint 0–1 (single instance), in-memory backplane is sufficient.
- Hub authentication must reuse the same JWT middleware from SYS-02 — no separate auth mechanism.
- Client joins a tenant-scoped SignalR group on connect (`group = tenantId`) so messages are never broadcast cross-tenant.

#### 🟢 ENABLES
M-02, M-03, M-11.

#### ✅ Acceptance Criteria

**Instagram Webhook:**
- [ ] OAuth flow: merchant connects their Instagram Business account via "Connect Instagram" button
- [ ] Webhook endpoint `POST /webhooks/instagram` receives DM events and responds 200 within 5 seconds
- [ ] HMAC-SHA256 signature verified on every inbound request — invalid signature returns 403
- [ ] Incoming DM saved to Messages table with correct `TenantId`, `ConversationId`, sender info, and timestamp
- [ ] `FindOrCreate` logic: Customer record created on first message from a new Instagram user
- [ ] Outgoing message sent via `POST /me/messages` Instagram API
- [ ] 429 handling: exponential backoff (1s → 2s → 4s → max 30s)
- [ ] Expired page tokens regenerated automatically

**SignalR Real-time Hub:**
- [ ] SignalR Hub established at `/hubs/inbox`
- [ ] Client connects with valid JWT — unauthenticated connections rejected
- [ ] Client joins tenant-scoped group on connect — only receives messages for their tenant
- [ ] New incoming DM triggers `ReceiveMessage` event to all connected clients in tenant group within 2 seconds of webhook receipt
- [ ] Client auto-reconnects on disconnect with exponential backoff
- [ ] Redis backplane configured for production (activated when instance count > 1)
- [ ] Mock webhook controller available for local development — simulates DM events without needing Meta verification

---

### SYS-05 · CI/CD Pipeline & DevOps
`Sprint 0` | `Priority: HIGH` | `Story Points: 5`

#### 🔴 BLOCKS ON
- Nothing — can be set up in parallel with SYS-01.

#### 📋 IMPLEMENTATION NOTES
- Repository structure (monorepo vs separate repos for backend/frontend) must be decided before pipeline is configured.
- Environment naming must be agreed on Day 1: `dev` / `staging` / `prod`.
- Branch strategy: `main` → auto-deploy to dev. `release/*` → manual deploy to staging/prod.

#### 🟢 ENABLES
All stories — enables the development and deployment workflow.

#### ✅ Acceptance Criteria
- [ ] GitHub Actions workflow: triggers on PR → runs tests → blocks merge if tests fail
- [ ] Auto-deploy to `dev` environment on merge to `main`
- [ ] Manual approval gate for `staging` and `prod` deploys
- [ ] Environment variables managed via GitHub Secrets — no secrets in code
- [ ] Rollback: one-click revert to previous deployment
- [ ] Build time < 5 minutes for backend, < 3 minutes for frontend
- [ ] Branch naming convention and PR template documented in `CONTRIBUTING.md`

---

### SYS-07 · Feature Flag System
`Sprint 0` | `Priority: HIGH` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **SYS-01** — `TenantFeatures` table must exist.

#### 📋 IMPLEMENTATION NOTES
- All feature flags must be enumerated and seeded before the table is created. Minimum set: `ai_reply_suggestions`, `ai_order_extraction`, `ai_auto_confirm`, `kanban_view`.
- Default value per flag must be decided: new tenants inherit defaults. Most AI flags default to `OFF`; UI flags default to `ON`.
- Flag evaluation must be fast — cache flag values per tenant with a short TTL (30 seconds) to avoid DB hit on every request.

#### 🟢 ENABLES
All AI stories (Phase 2+), subscription tier gating (Phase 3).

#### ✅ Acceptance Criteria
- [ ] `TenantFeatures` table: `(TenantId, FeatureKey, IsEnabled, UpdatedAt)`
- [ ] API middleware checks feature flag before executing any flagged feature — returns 403 with descriptive message if disabled
- [ ] Angular UI conditionally renders features based on flag value from a `/features` endpoint
- [ ] Admin panel: toggle any flag for any tenant without restart
- [ ] Default flag values seeded for new tenants on registration
- [ ] Flag changes propagate in < 30 seconds (cache TTL)

---

---

## USER STORIES — Phase 1

---

### M-01 · Merchant Authentication & Registration
`Sprint 0` | `Priority: P0` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **SYS-02** — Auth system must exist.
- **SYS-01** — Tenants table must exist to create new tenant on registration.

#### 📋 IMPLEMENTATION NOTES
- Registration creates both a Tenant record and an Owner user in a single transaction — both succeed or both roll back.
- Email verification is required before Instagram connection is allowed (not before login).

#### 🟢 ENABLES
M-02, M-07, M-14, and all merchant-facing stories.

#### ✅ Acceptance Criteria
- [ ] Merchant registers with: business name, email, password — creates new Tenant + Owner user atomically
- [ ] Registration validates: unique email per platform, password min 8 chars with complexity rule
- [ ] Verification email sent on registration (AWS SES) — link valid 24 hours
- [ ] Login: returns JWT access token (15-min expiry) + refresh token (30-day expiry)
- [ ] Login failure: invalid credentials → generic error message (no hint whether email vs password is wrong)
- [ ] Logout: refresh token revoked server-side
- [ ] "Remember me": extends refresh token to 30 days; unchecked = session only

---

### AD-01 · Admin Authentication
`Sprint 0` | `Priority: P0` | `Story Points: 3`

#### 🔴 BLOCKS ON
- **SYS-02** — Auth system must exist.

#### 📋 IMPLEMENTATION NOTES
- Admin accounts are seeded manually — no self-registration UI for admins.
- Admin role must be completely isolated from Merchant role at the token level.

#### 🟢 ENABLES
AD-02, AD-03, AD-04, AD-05.

#### ✅ Acceptance Criteria
- [ ] Admin logs in with email + password — receives JWT with `role: Admin` claim
- [ ] Admin token grants access to `/admin/*` routes and is rejected on all `/merchant/*` routes
- [ ] Initial admin account seeded via migration script (not UI)
- [ ] Failed login: lockout after 5 attempts (same SYS-02 mechanism)

---

### M-02 · Unified Inbox (Manual Mode)
`Sprint 1` | `Priority: P1` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **SYS-03** — Instagram webhook must be receiving messages AND SignalR hub must be operational (both now in SYS-03).
- **M-01** — Merchant must exist and be authenticated.

#### 📋 IMPLEMENTATION NOTES
- Must have at least one real test Instagram account with DMs before acceptance testing.
- **Phase 1 scope boundary:** Implement only the provider-account selector required by the unified Inbox. Search, tag, assignment, and multi-select filters remain M-05/M-04 Phase 2 work.

#### 🟢 ENABLES
M-03, M-04 (Phase 2).

#### ✅ Acceptance Criteria
- [ ] Merchant sees one unified list containing conversations from every connected Instagram account in the tenant
- [ ] Inbox defaults to All channels and can filter by one tenant-owned provider account using a URL-backed `channelId`
- [ ] Each row shows: customer name (or Instagram handle), channel display name/provider badge, last message preview (max 60 chars), relative timestamp ("2m ago")
- [ ] Unread conversations visually distinct: bold text + unread count badge
- [ ] Tenant-wide unread count remains in navigation; the selected account shows its authoritative filtered unread count
- [ ] List sorted by most recent message, descending
- [ ] Clicking conversation navigates to message thread (M-03)
- [ ] New incoming message causes conversation to bubble to top without page refresh (real-time via SignalR, set up in SYS-03)
- [ ] Realtime from another account updates the tenant unread total without inserting into a mismatched filtered list
- [ ] Historical conversations remain visible for unhealthy accounts; sending is disabled only for the open conversation's own unavailable channel
- [ ] Phase 1: No tags, AI indicators, assignment filter, or multi-select channel filter

---

### M-03 · Real-time Chat
`Sprint 1` | `Priority: P1` | `Story Points: 3`

#### 🔴 BLOCKS ON
- **SYS-03** — Instagram API must be connected AND SignalR hub must be operational.
- **M-02** — Inbox must exist to navigate from.

#### 📋 IMPLEMENTATION NOTES
- Optimistic UI for sent messages must handle Instagram API failure gracefully — show "failed to send" if webhook callback doesn't confirm within 5 seconds.
- Phase 1 chat is plain send/receive only. AI suggestion panel is Phase 2 (AI-06).

#### 🟢 ENABLES
M-11 (order confirmations sent via chat), AI-06 (Phase 2 reply suggestions displayed in this view).

#### ✅ Acceptance Criteria
- [ ] Message thread shows full conversation history, newest at bottom
- [ ] Merchant types message and presses Send → message appears immediately (optimistic UI)
- [ ] Message sent via Instagram API → delivery confirmed → status: Sent → Delivered → Read
- [ ] Incoming customer message appears in thread within 2 seconds (SignalR push from SYS-03)
- [ ] Customer's last active timestamp shown at top of thread
- [ ] Chat header identifies the exact provider account and outbound send/retry/seen always use `Conversation.ChannelId`
- [ ] All messages scoped to current merchant's tenant — cross-tenant messages never visible
- [ ] Instagram API send failure: message marked "Failed", retry option shown
- [ ] Phase 1: No AI suggestion panel, no reply draft, no extraction sidebar

---

### M-07 · Customer Profiles (Basic CRUD)
`Sprint 2` | `Priority: P2` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **SYS-01** — Customers table must exist.
- **M-01** — Merchant must be authenticated.

#### 📋 IMPLEMENTATION NOTES
- Phase 1: CRUD only — no AI insights, no conversation history analysis. AI enrichment is Phase 2 (M-06, AI-03).
- Customer records are created automatically by SYS-03 `FindOrCreate` — this story adds the management UI on top of existing data.

#### 🟢 ENABLES
M-06 (AI-powered CRM panel in Phase 2), AI-03, AI-04.

#### ✅ Acceptance Criteria
- [ ] Customer list: paginated (25/page), sortable by name / last active / total orders
- [ ] Customer search: by name, phone number, Instagram handle
- [ ] Customer detail page shows: name, phone, address, Instagram handle, conversation count, order count
- [ ] Merchant can manually edit: name, phone, address, notes field
- [ ] Customer created automatically on first Instagram DM (via SYS-03 FindOrCreate)
- [ ] Phase 1: No AI-generated insights, no tag panel, no CRM side panel

---

### M-14 · Product Catalog
`Sprint 2` | `Priority: P2` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **SYS-01** — Products and ProductVariants tables must exist.
- **M-01** — Merchant must be authenticated.

#### 📋 IMPLEMENTATION NOTES
- Product data feeds directly into AI extraction context in Phase 2 — schema decisions here affect AI accuracy later. Do not simplify `variants` structure.
- `in_stock` boolean flag is the MVP stock indicator. Quantity tracking (`stock_quantity` integer column) should be added to the migration now as `NULL` — it costs nothing and avoids a schema migration when Phase 3 stock management (M-13) is built.

#### 🟢 ENABLES
M-10, M-08, M-13 (Phase 3), AI-02 (product data feeds extraction context).

#### ✅ Acceptance Criteria
- [ ] Create product: name, SKU (optional), description, `is_active` toggle
- [ ] Product variants: each product has 1–N variants; variant fields: label (e.g. "أسود · M"), price (piastres), `in_stock` boolean
- [ ] Duplicate product: copies product + all variants as a new draft — fastest way to create size/colour variations
- [ ] Edit and delete products (soft delete — `is_active = false`, not physical deletion)
- [ ] Product list: paginated, filterable by `is_active` status
- [ ] `stock_quantity INTEGER NULL` column added to `ProductVariants` table (unused in Phase 1, consumed in M-13)
- [ ] Inactive products excluded from AI extraction context (Phase 2)

---

### M-21 - Attach Product in Chat
`Sprint 3` | `Priority: P1` | `Story Points: 3`

#### BLOCKS ON
- **M-03** - Chat and exact-channel outbound delivery must exist.
- **M-14** - The tenant product catalog must exist.
- **SYS-03** - Instagram messaging and delivery receipts must work.

#### IMPLEMENTATION NOTES
- One logical TagerAI message may contain optional text and one to ten immutable product snapshots.
- Instagram receives optional text and one Generic Template carousel as separate provider deliveries.
- Product links use the public storefront route and every retry remains bound to the conversation's exact channel.
- See [M21_ATTACH_PRODUCT_IN_CHAT_IMPLEMENTATION_PLAN.md](./M21_ATTACH_PRODUCT_IN_CHAT_IMPLEMENTATION_PLAN.md) for the complete contract and rollout record.

#### ENABLES
Manual product selling directly from the unified Inbox.

#### Acceptance Criteria
- [ ] Product picker button is available in the chat composer.
- [ ] Picker searches active catalog products and shows name, EGP price, thumbnail, and shareability.
- [ ] Merchant can attach one through ten distinct products to one logical message.
- [ ] Selected products render as immutable rich cards in optimistic UI, history, and realtime events.
- [ ] Instagram receives one Generic Template carousel with HTTPS images and storefront links.
- [ ] Optional typed text is delivered separately under the same logical TagerAI message.
- [ ] Partial failure and retry operate per delivery part without duplicating successful sends.
- [ ] Exact conversation channel is used for send, retry, seen, and receipt updates.

---

### M-10 · Order Details View
`Sprint 3` | `Priority: P3` | `Story Points: 3`

#### 🔴 BLOCKS ON
- **SYS-01** — Orders table must exist.
- **M-14** — Products must exist as line items.

#### 📋 IMPLEMENTATION NOTES
- This view is the foundation that M-09 (status tracking) and M-11 (confirmation) build on top of. Build the read-only view first, then layer status controls in M-09.

#### 🟢 ENABLES
M-09, M-11, M-08, M-12 (Kanban card click opens this view).

#### ✅ Acceptance Criteria
- [ ] Shows: order ID, creation date, status badge, customer name + contact
- [ ] Line items: product name, variant label, quantity, unit price, line total
- [ ] Order total, shipping address, notes
- [ ] Conversation link: "View source conversation" navigates to the DM that created this order
- [ ] Status history timeline: each status change shown with timestamp and actor

---

### M-09 · Order Status Tracking (Manual)
`Sprint 3` | `Priority: P3` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **M-10** — Order detail view must exist.

#### 📋 IMPLEMENTATION NOTES
- Status state machine must be enforced server-side — client cannot skip states or go backwards except via explicit "return" or "cancel" transitions.
- Status enum: `New → Confirmed → Preparing → Ready → Shipped → Delivered → Complete`. Cancellation and Return available from any non-Delivered state.

#### 🟢 ENABLES
M-11 (confirmation triggered on status = Confirmed), M-08 (CSV export filters by status), M-12 (Kanban columns = statuses).

#### ✅ Acceptance Criteria
- [ ] Merchant updates order status via dropdown or action button on order detail
- [ ] Each status transition logged in `OrderStatusHistory`: `(OrderId, FromStatus, ToStatus, ChangedBy, ChangedAt, Note)`
- [ ] Invalid transitions rejected: cannot go from `Shipped` back to `New`
- [ ] Cancel order: moves to `Cancelled`, prompts for optional reason
- [ ] Return: available from `Delivered` or `Complete`, logs return reason
- [ ] Status change updates customer tag recalculation (returned order → `has_returned` flag)

---

### M-11 · Order Confirmation (Manual Send)
`Sprint 3` | `Priority: P3` | `Story Points: 3`

#### 🔴 BLOCKS ON
- **SYS-03** — Instagram messaging must work (to send the confirmation via DM).
- **M-09** — Order must have a confirmed status before confirmation is sent.

#### 📋 IMPLEMENTATION NOTES
- Phase 1: merchant clicks "Send Confirmation" — manual trigger. Phase 3 automates this (AI-08).
- Confirmation message template must be tenant-configurable — do not hardcode.

#### 🟢 ENABLES
AI-08 (Phase 3 automates this flow), customer trust in the platform.

#### ✅ Acceptance Criteria
- [ ] "Send Confirmation" button appears on order detail when status = `Confirmed`
- [ ] Clicking opens preview modal showing the confirmation message text
- [ ] Merchant can edit message text before sending
- [ ] Confirmation sent as DM to the customer via Instagram API (SYS-03)
- [ ] On success: button changes to "Confirmation Sent", timestamp recorded
- [ ] If Instagram send fails: error shown, retry available
- [ ] Default template configurable in merchant settings: uses order summary tokens

---

### M-08 · CSV Export
`Sprint 3` | `Priority: P4` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **M-09** — Orders must exist with status tracking.
- **M-14** — Product data must exist for line items.

#### 📋 IMPLEMENTATION NOTES
- Arabic text from customer names and addresses must be UTF-8 BOM encoded — Excel on Windows requires BOM to render Arabic correctly.

#### 🟢 ENABLES
Merchant's daily shipping workflow with external shipping.

#### ✅ Acceptance Criteria
- [ ] Merchant selects orders via checkboxes (or "Select All") on order list
- [ ] Downloaded `.csv` contains correct columns in correct order per carrier spec
- [ ] Arabic text (customer names, addresses) renders correctly in Excel (UTF-8 BOM)
- [ ] Exported orders marked with `ExportedAt` timestamp — re-export shows warning "already exported"
- [ ] Filter before export: restrict to date range or status before downloading
- [ ] Empty selection → export button disabled with tooltip "Select at least one order"

---

---

# ═══════════════════════════════════════
# PHASE 2 — AI Assistant + Intelligence
# ═══════════════════════════════════════

**Duration:** 4 Weeks (Sprint 4–7)
**Goal:** Launch-ready product with AI value proposition. AI assists the merchant — suggests, extracts, tags, alerts. Merchant always approves.
**Phase 2 Rule:** No AI action executes without merchant review. AI is a co-pilot, never autopilot.

---

## SYSTEM STORIES — Phase 2

---

### SYS-10 · OpenAI API Integration
`Sprint 4` | `Priority: HIGHEST` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **SYS-07** — Feature flags must exist to gate AI features per tenant.
- OpenAI API key must be provisioned and stored in Secrets Manager before Sprint 4 starts.

#### 📋 IMPLEMENTATION NOTES
- **Model:** GPT-4o-mini (cost efficiency + Arabic dialect support). Decision is locked — do not swap to GPT-4o without re-evaluating token budget.
- **Token budget per call:** 2,000 input + 500 output max for extraction calls; 1,500 input + 400 output for reply suggestions.
- **Prompt versioning is mandatory** before any prompt goes to production — enables rollback without redeployment.
- All prompts must be tested against 50+ Egyptian Arabic/Franco conversations collected during Phase 1 before AI stories begin.

#### 🟢 ENABLES
AI-01, AI-02, AI-06, AI-07, AI-11.

#### ✅ Acceptance Criteria
- [ ] OpenAI client configured with API key from Secrets Manager (never hardcoded, never in config files)
- [ ] All prompts stored in `Prompts` table: `(PromptId, PromptKey, Version, Content, IsActive, CreatedAt, CreatedBy)`
- [ ] Active prompt fetched by key at runtime — swapping active prompt requires no redeployment
- [ ] Token usage logged per call per tenant: `(TenantId, PromptKey, InputTokens, OutputTokens, CostUSD, Timestamp)`
- [ ] Monthly cost per tenant queryable by admin
- [ ] Rate limit handling: 429 → exponential backoff → admin alert if sustained
- [ ] Retry logic: up to 3 retries with 1s/2s/4s delays
- [ ] Circuit breaker: if OpenAI 5xx for 30 consecutive seconds → fallback to "AI unavailable" mode

---

### SYS-18 · Background Job Processing
`Sprint 5–6` | `Priority: MEDIUM` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **SYS-01** — Job state persisted in DB.

#### 📋 IMPLEMENTATION NOTES
- **Decision locked:** Hangfire with PostgreSQL persistence. Do not use in-memory storage — jobs must survive server restarts.
- Priority queues: `critical` (conversation AI, inline user actions), `normal` (data extraction, tagging), `low` (analytics, FAQ extraction, reports).
- Hangfire dashboard must be behind admin auth — do not expose publicly.

#### 🟢 ENABLES
AI-03, AI-04, AI-09, AI-10, M-16, M-19.

#### ✅ Acceptance Criteria
- [ ] Hangfire configured with SQL Server persistence (not in-memory)
- [ ] Three priority queues: `critical`, `normal`, `low`
- [ ] Failed jobs: automatic retry with delay (1 min → 5 min → 30 min) — after 3 failures, moves to `dead` queue
- [ ] Dead queue monitored: admin alerted on accumulation > 5 dead jobs
- [ ] Hangfire dashboard at `/admin/jobs` — admin-only route
- [ ] Job execution logged: `(JobId, JobType, TenantId, StartedAt, CompletedAt, Status, ErrorMessage)`
- [ ] No job blocks the main HTTP request thread — all background work is truly async

---

---

## USER STORIES — Phase 2

---

### AI-01 · Arabic/Franco NLP Foundation
`Sprint 4` | `Priority: P0` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **SYS-10** — OpenAI integration must be live.

#### 📋 IMPLEMENTATION NOTES
- Test dataset must be collected during Phase 1: minimum 50 real Egyptian conversations covering Arabic, Franco, and mixed inputs.
- The prompt built here becomes the base system prompt that AI-02, AI-03, AI-06 extend — invest time here.
- Dialects to support: Egyptian Arabic (standard), Franco-Arabic (Latin + digits), mixed Arabic-Franco in same message.

#### 🟢 ENABLES
AI-02, AI-03, AI-05, AI-06, AI-11, M-19.

#### ✅ Acceptance Criteria
- [ ] System prompt correctly identifies customer intent in Egyptian Arabic, Franco, and mixed messages
- [ ] Intent classification: `purchase | inquiry | complaint | followup | unclear` — returned as structured JSON
- [ ] Handles common Franco patterns: `3ayez`, `7elwa`, `bkam`, `fein`, `w enta`, `mesh 3arfaa`
- [ ] Handles mixed-script sentences: "3ayez el size M بلوزة السودا"
- [ ] Tested against 50-conversation dataset with human-reviewed ground truth
- [ ] Intent accuracy ≥ 85% on test dataset before graduating to AI-02

---

### AI-11 · Confidence Scoring
`Sprint 4` | `Priority: P0` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **AI-01** — NLP foundation must exist.

#### 📋 IMPLEMENTATION NOTES
- Confidence scores are per-field, not per-message. A message can have high confidence on product name but low confidence on address.
- Threshold values: ≥ 0.80 = green (auto-accept safe), 0.60–0.79 = amber (review recommended), < 0.60 = red (do not use without human correction).

#### 🟢 ENABLES
AI-02, AI-06, AI-07.

#### ✅ Acceptance Criteria
- [ ] Every extracted field returns a confidence score: float [0.0, 1.0]
- [ ] Confidence scores included in all extraction JSON responses
- [ ] UI renders confidence as color-coded indicator: green / amber / red
- [ ] Fields below 0.60 threshold flagged — UI highlights field and prompts merchant to verify
- [ ] Confidence scores logged per extraction — used for prompt F1 score calculation (nightly job)

---

### AI-07 · Safety Guardrails
`Sprint 4` | `Priority: P0` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **AI-11** — Confidence scoring must exist (low-confidence replies are filtered here).

#### 📋 IMPLEMENTATION NOTES
- The safety layer runs after generation, before display. It never modifies — it blocks or flags.
- Blacklist patterns must be defined by the team before implementation: examples include prices not in the product catalog, promises about delivery dates, refund commitments.

#### 🟢 ENABLES
AI-02, AI-06 (all AI outputs pass through this before reaching the merchant).

#### ✅ Acceptance Criteria
- [ ] Any AI suggestion with overall confidence < 0.60 is blocked from display — shows "No suggestion available" instead
- [ ] Blacklisted content patterns never surface in reply suggestions (configurable pattern list)
- [ ] If AI generates a reply that contradicts known product data (wrong price, unavailable size), reply is flagged as potentially incorrect
- [ ] All blocked/flagged suggestions logged for prompt quality review
- [ ] Guardrail patterns configurable by admin without code change

---

### AI-02 · Order Extraction (Suggestion Mode)
`Sprint 5` | `Priority: P1` | `Story Points: 13`

#### 🔴 BLOCKS ON
- **SYS-10** — OpenAI integration.
- **AI-01** — NLP foundation.
- **AI-11** — Confidence scoring.
- **AI-07** — Safety guardrails.
- **M-14** — Product catalog must exist as context for extraction.

#### 📋 IMPLEMENTATION NOTES
- Extraction runs as a background job (SYS-18) — it does not block the webhook response.
- The full conversation thread (last 10 messages) plus the tenant's product catalog is sent as context. Product catalog is injected as a structured list — not free-form text.
- An OrderDraft is created for every extraction with intent = `purchase` and confidence ≥ 0.60. Merchant must confirm before it becomes a real Order.
- F1 score measurement: compare extracted fields against merchant-confirmed order fields nightly.

#### 🟢 ENABLES
AI-05, AI-08 (Phase 3 auto-confirm).

#### ✅ Acceptance Criteria
- [ ] Extraction triggered automatically after each new message if conversation has purchase intent
- [ ] Extracted fields: `product_name`, `variant` (size/colour), `phone`, `address`, `intent`, `confidence_scores` (per field)
- [ ] OrderDraft created automatically when intent = `purchase` and critical fields confidence ≥ 0.60
- [ ] OrderDraft displayed with color-coded confidence per field: green/amber/red
- [ ] Merchant can edit any field in the draft before confirming
- [ ] Confirming draft promotes it to a real Order and triggers CRM update
- [ ] Context linking: messages spread across 3 separate bubbles correctly merged as one order
- [ ] Extraction accuracy target: F1 Score ≥ 0.85 on 50-order test set (measured at end of Sprint 5)
- [ ] Extraction completes in ≤ 3 seconds end-to-end (webhook receipt → OrderDraft visible in UI)

---

### AI-06 · Reply Suggestions
`Sprint 5` | `Priority: P1` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **SYS-10** — OpenAI integration.
- **AI-01** — NLP foundation.
- **AI-07** — Safety guardrails (all suggestions pass through this).
- **M-03** — Chat view must exist to display suggestions in.

#### 📋 IMPLEMENTATION NOTES
- Reply suggestion runs in parallel with AI-02 extraction — separate prompt, same trigger, parallel async tasks.
- Context: detected intent + product catalog + last 20 confirmed merchant replies (few-shot examples for tone learning).
- Tone learning: each reply the merchant sends is saved to `TraderReplySamples` table. Next suggestion batch includes these as few-shot examples.
- Language matching: suggest in the same script the customer used (Arabic / Franco / mixed).

#### 🟢 ENABLES
Merchant reply speed improvement, M-19 (FAQ templates feed into reply suggestion pool).

#### ✅ Acceptance Criteria
- [ ] Suggestion appears in a side panel in the chat view (M-03) within 4 seconds of new message
- [ ] Merchant can: accept and send as-is, edit then send, or ignore and type manually
- [ ] No automatic sending — merchant clicks Send explicitly
- [ ] Four intent-based reply types: purchase confirmation, product inquiry, complaint response, followup status
- [ ] Suggestion language matches customer's dominant language in the conversation
- [ ] Outcome tracked: `accepted | edited | rejected` stored in `ConversationSuggestions` table
- [ ] Acceptance rate displayed in dashboard (M-18) as a quality metric

---

### AI-03 · Customer Data Extraction
`Sprint 6` | `Priority: P2` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **SYS-18** — Background job required.
- **AI-01** — NLP foundation.
- **M-07** — Customer profiles must exist as write target.

#### 📋 IMPLEMENTATION NOTES
- Extraction runs as a background job after each confirmed order, not on every message — limits cost.
- Only updates fields not manually set by merchant (respects manual overrides).

#### 🟢 ENABLES
AI-04 (tagging uses extracted profile data), AI-09 (Phase 3 continuous updates), M-06 (CRM panel shows extracted insights).

#### ✅ Acceptance Criteria
- [ ] Background job extracts: preferred product types, size preferences, price sensitivity signals, communication style
- [ ] Extracted data written to customer profile — does not overwrite manually entered fields
- [ ] Preferences shown in customer profile: "Usually orders size M", "Asks about discounts frequently"
- [ ] Extraction confidence shown per insight — low-confidence insights shown with amber indicator

---

### AI-04 · Auto-tagging
`Sprint 6` | `Priority: P2` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **SYS-18** — Background job required.
- **AI-03** — Customer profile data must be populated.
- **M-04** — Tags system must exist.

#### 📋 IMPLEMENTATION NOTES
- Auto-tags must be distinguishable from manual tags in both DB and UI. `source` field: `ai` vs `manual`.
- Manual tags are never overwritten by the auto-tagging job.

#### 🟢 ENABLES
M-06 (CRM panel shows tags), M-12 (Kanban can filter by tag), M-18 (dashboard shows tag distribution).

#### ✅ Acceptance Criteria
- [ ] Auto-tags applied per conversation and per customer based on behavior patterns
- [ ] Minimum tag set: `purchase_intent`, `high_value`, `repeat_customer`, `complaint`, `price_sensitive`, `needs_followup`
- [ ] AI-suggested tags show with confidence score — merchant can accept or dismiss individual suggestions
- [ ] Accepted AI tags visually distinct from manual tags in UI (AI badge icon)
- [ ] Tag distribution chart feeds into M-18 dashboard

---

### AI-05 · Missing Data Detection
`Sprint 6` | `Priority: P2` | `Story Points: 3`

#### 🔴 BLOCKS ON
- **AI-02** — Order extraction must exist (detects gaps in extraction output).
- **AI-11** — Confidence scoring drives gap detection.

#### 📋 IMPLEMENTATION NOTES
- Missing data detection runs immediately after extraction — it is a post-processing step, not a separate AI call.
- The "clarification prompt" suggestion must match the conversation's language.

#### ✅ Acceptance Criteria
- [ ] After extraction, system identifies fields with null value or confidence < 0.60
- [ ] Missing field notification shown in OrderDraft review panel: "Phone number not found — ask customer"
- [ ] AI suggests a clarification message for the merchant to send (e.g., "ممكن تديني رقم تليفونك؟")
- [ ] Merchant can send the AI-suggested clarification with one click
- [ ] After customer replies with missing data, extraction re-runs automatically on the new message

---

### M-04 · Conversation Tags (Manual + AI)
`Sprint 6` | `Priority: P2` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **SYS-01** — Tags table must exist.
- **M-02** — Inbox must work (tags displayed there).

> **Note:** Built in Phase 2 with AI from the start. No Phase 1 manual-only version exists.

#### 📋 IMPLEMENTATION NOTES
- Tag schema must include `source` field: `manual` vs `ai`. Required to display AI tags differently in UI.

#### 🟢 ENABLES
AI-04 (AI applies tags using this system), M-05 (search filters by tag), M-12 (Kanban filters by tag).

#### ✅ Acceptance Criteria
- [ ] Merchant creates custom tags with name and color
- [ ] Multiple tags assignable to one conversation
- [ ] Tags display as color-coded badges on conversation row in inbox (M-02)
- [ ] Filter conversations in inbox by one or more tags
- [ ] AI-suggested tags (from AI-04) appear with AI indicator and confidence — merchant accepts or dismisses
- [ ] Remove tag: one click on badge → removed immediately

---

### M-06 · CRM Panel (AI-Powered)
`Sprint 6` | `Priority: P2` | `Story Points: 5`

> **Note:** Built in Phase 2 with AI insights. No Phase 1 version exists.

#### 🔴 BLOCKS ON
- **M-07** — Customer profile must exist.
- **AI-03** — AI extraction must be populating profiles.

#### 📋 IMPLEMENTATION NOTES
- Panel must lazy-load — do not block the chat view opening while CRM data loads.
- API contract for `/customers/{id}/crm-summary` must be defined before frontend starts this story.

#### ✅ Acceptance Criteria
- [ ] Side panel opens automatically when merchant opens a conversation
- [ ] Shows: customer name, total orders, total spent, last order date, days since last contact
- [ ] Shows: AI-detected preferences (e.g., "prefers dark colors", "always asks about discounts")
- [ ] Shows: customer tier — "First-time buyer" / "Repeat customer" / "High-value customer" (by order count + spend thresholds)
- [ ] Shows: merchant notes field (free text, editable inline)
- [ ] Phase 2: AI-generated insights, not just SQL aggregations

---

### M-16 · Follow-up Alerts (AI-Driven)
`Sprint 6` | `Priority: P2` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **SYS-18** — Background job must run daily check.
- **AI-01** — NLP required to detect purchase intent in old conversations.

#### 📋 IMPLEMENTATION NOTES
- Alert threshold (days since last message without order) must be configurable per merchant. Default: 3 days.
- **Phase 2 scope:** Alerts surfaced in-app only. Email/push notification is Phase 3.

#### 🟢 ENABLES
AI-10 (Phase 3 proactive detection), M-17 (Phase 3 daily alert digest).

#### ✅ Acceptance Criteria
- [ ] Background job runs daily: finds conversations where purchase intent detected but no order created, last message > threshold days ago
- [ ] Alert card shows: customer name, last message excerpt, days since contact, AI-suggested follow-up action
- [ ] Merchant clicks alert → navigates to conversation with AI reply suggestion pre-loaded
- [ ] Merchant dismisses alert → removed from list with snooze option ("remind in 3 days")
- [ ] Threshold configurable per merchant: 2, 3, 5, or 7 days
- [ ] Phase 2: In-app only — no email

---

### M-19 · FAQ Extraction
`Sprint 6` | `Priority: P2` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **AI-01** — NLP required for question clustering.
- **SYS-18** — Background job for weekly analysis.

#### 📋 IMPLEMENTATION NOTES
- Question similarity threshold for clustering: two questions are the "same" if > 80% semantic overlap.
- Minimum conversation count before FAQ extraction is meaningful: 50 conversations. Show "More data needed" until threshold is reached.

#### 🟢 ENABLES
AI-06 improvement (common questions get better template suggestions), M-18 dashboard (FAQ trends).

#### ✅ Acceptance Criteria
- [ ] Background job runs weekly — analyzes all conversations from past 30 days
- [ ] Clusters similar questions and surfaces top 10–20 by frequency
- [ ] Shows: question text (most common phrasing), occurrence count, example conversation links
- [ ] Merchant clicks any FAQ → opens "Create Template Reply" for that question
- [ ] Saved template reply auto-suggested by AI-06 when same question detected in future
- [ ] FAQ list refreshes weekly automatically

---

### M-05 · Search (AI-Enhanced)
`Sprint 7` | `Priority: P3` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **AI-01** — NLP required for typo handling and Arabic text normalization.

#### 📋 IMPLEMENTATION NOTES
- Search engine choice: PostgreSQL full-text search (recommended for MVP — avoids ElasticSearch infrastructure) vs ElasticSearch (better at scale). Decide before Sprint 7 starts.
- Search index scope: customers, orders, conversations, messages — each is a separate search scope.

#### ✅ Acceptance Criteria
- [ ] Global search bar (keyboard shortcut: `Cmd/Ctrl + K`) searches across: customer names, phones, order IDs, message content
- [ ] Results appear as merchant types (debounced 300ms)
- [ ] Supports Arabic text, Franco transliteration, and English
- [ ] Handles common typos (fuzzy match)
- [ ] Result type labeled: Customer / Order / Message
- [ ] Clicking result navigates to correct detail view

---

### M-12 · Kanban Board
`Sprint 7` | `Priority: P3` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **M-09** — Orders must exist with status tracking.
- **M-10** — Order detail view works when card is clicked.

#### 📋 IMPLEMENTATION NOTES
- Drag-and-drop library: Angular CDK DragDrop (already in Angular) — no additional library required. Decision locked.
- Real-time Kanban card movement uses the same SignalR connection from SYS-03 — no new infrastructure needed.

#### 🟢 ENABLES
M-17 (Phase 3 daily alerts link directly to Kanban cards).

#### ✅ Acceptance Criteria
- [ ] Columns: New | Confirmed | Preparing | Ready | Shipped — matching M-09 status enum
- [ ] Each card shows: customer name, product summary, total price, order age (hours/days)
- [ ] Drag card between columns → order status updated immediately, status history entry created
- [ ] Filter board: by date range, delivery city, product name
- [ ] Real-time: status updated elsewhere (order detail) → Kanban card moves column without page refresh (SignalR from SYS-03)
- [ ] Card click → opens M-10 order detail in slide-over panel without leaving Kanban

---

### M-18 · Dashboard with AI Insights
`Sprint 7` | `Priority: P3` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **AI-04** — Tag distribution requires auto-tagging running.
- Minimum 2 weeks of order data must exist for AI narrative to be meaningful.

#### 📋 IMPLEMENTATION NOTES
- AI narrative insight generation requires sufficient data. If launching fresh: show placeholder "Insights available after 2 weeks of usage."

#### ✅ Acceptance Criteria
- [ ] Time period selector: Today / This Week / This Month / Custom
- [ ] Summary cards: total orders, total revenue, new customers, repeat customer rate
- [ ] Top 5 products by order volume with AI restock timing suggestion
- [ ] Customer tag distribution chart (from AI-04)
- [ ] Conversion rate: (conversations with purchase intent / conversations with order created) %
- [ ] AI narrative summary: 2–3 AI-generated sentences interpreting the charts
- [ ] Busiest hours heatmap based on message volume (from conversation timestamps)

---

### AD-03 · Platform Settings
`Sprint 7` | `Priority: P3` | `Story Points: 3`

#### 🔴 BLOCKS ON
- **AD-01** — Admin must be authenticated.

#### ✅ Acceptance Criteria
- [ ] Admin sets global defaults: default language, default notification templates
- [ ] Configures AI confidence thresholds globally (applied to new tenants)
- [ ] Enables/disables features globally via SYS-07 flags
- [ ] Settings changes apply to new merchant onboarding immediately
- [ ] Existing merchants can override global settings at tenant level

---

### AD-04 · System Logs
`Sprint 7` | `Priority: P3` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **AD-01** — Admin authentication.

#### 📋 IMPLEMENTATION NOTES
- Logging infrastructure can use the same DB (audit_logs table from SYS-01) or a dedicated log sink (Application Insights, CloudWatch). Decision must be made before Sprint 7.

#### ✅ Acceptance Criteria
- [ ] Log entries for: logins (success + failed), data modifications, AI actions, errors, admin actions
- [ ] Filter by: tenant, date range, severity (info / warning / error), action type
- [ ] Full-text search across log messages
- [ ] Export filtered logs as CSV
- [ ] Logs retained minimum 30 days (configurable)
- [ ] Critical errors (5xx, AI failures, webhook failures) highlighted distinctly

---

---

# ═══════════════════════════════════════
# PHASE 3 — AI Autonomous + Advanced
# ═══════════════════════════════════════

**Duration:** 3–4 Weeks (Sprint 8–10)
**Goal:** Full automation with merchant opt-in. AI can act autonomously for pre-approved action types.
**Phase 3 Rule:** Every autonomous action requires explicit merchant opt-in toggle. Default is always OFF. Merchant can revert to Phase 2 mode at any time.

---

## USER STORIES — Phase 3

---

### AI-08 · Auto-send Order Confirmations (Autonomous)
`Sprint 8` | `Priority: P1` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **AI-02** — Order extraction must be running and accurate (F1 ≥ 0.85 gate must be passed).
- **M-11** — Manual confirmation flow must exist (AI extends it, not replaces it).

#### 📋 IMPLEMENTATION NOTES
- **Opt-in only.** Default: OFF. Merchant enables in settings.
- Autonomous send only fires when all critical field confidence ≥ 0.90. Below that, falls back to suggestion mode.
- Every auto-sent message logged in audit_logs with `actor = AI` for merchant review.

#### 🟢 ENABLES
Merchant time savings — high-confidence orders confirmed without any manual action.

#### ✅ Acceptance Criteria
- [ ] Auto-confirm toggle in merchant settings (default: OFF)
- [ ] When enabled: AI sends confirmation automatically when all fields confidence ≥ 0.90
- [ ] When disabled or confidence < 0.90: falls back to AI-06 suggestion mode (merchant reviews)
- [ ] Auto-sent confirmations shown in chat thread with AI indicator badge
- [ ] Merchant can undo auto-confirm within 5 minutes (sends correction DM to customer)
- [ ] Full audit log: every autonomous action logged with timestamp, confidence scores, and message content

---

### AI-09 · Continuous Profile Updates
`Sprint 8` | `Priority: P1` | `Story Points: 3`

#### 🔴 BLOCKS ON
- **AI-03** — Base extraction must be running.
- **SYS-18** — Background jobs required.

#### 📋 IMPLEMENTATION NOTES
- Profile updates run as a low-priority background job after each completed order — not after every message.
- Manually entered data is never overwritten.

#### ✅ Acceptance Criteria
- [ ] Customer profile updated automatically after each completed order
- [ ] AI computes: lifetime value trend, product affinity score, engagement frequency
- [ ] Profile shows "last updated by AI" timestamp
- [ ] Manually set fields preserved — AI only fills or updates AI-managed fields

---

### AI-10 · Proactive Follow-up Detection
`Sprint 8` | `Priority: P1` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **M-16** — Follow-up alert system must exist (this makes it proactive, not just reactive).
- **SYS-18** — Background job for continuous scanning.

#### 📋 IMPLEMENTATION NOTES
- Phase 2 (M-16) was time-based: "no contact in 3 days". Phase 3 is intent-based: AI detects conversations where customer was close to buying but dropped off mid-conversation.

#### 🟢 ENABLES
M-17 (AI-ranked daily digest), customer retention improvements.

#### ✅ Acceptance Criteria
- [ ] AI identifies conversations where customer showed purchase intent signals but conversation went cold (no order, no reply in > threshold)
- [ ] Proactive alert generated with AI-scored urgency: High / Medium / Low
- [ ] AI suggests personalized follow-up message based on what the customer was asking about
- [ ] Merchant approves and sends — no autonomous sending of follow-ups

---

### M-13 · Stock Management + AI Predictions
`Sprint 9` | `Priority: P2` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **M-14** — Products must exist. `stock_quantity` column already added in Phase 1 (nullable).

#### 📋 IMPLEMENTATION NOTES
- This story activates the `stock_quantity` column added to `ProductVariants` in M-14. No schema migration needed.
- AI velocity prediction requires minimum 4 weeks of order history to be meaningful.

#### ✅ Acceptance Criteria
- [ ] Merchant sets stock quantity per variant (activates the nullable column from M-14)
- [ ] Confirmed order decrements stock quantity for the relevant variant
- [ ] Low-stock threshold configurable per variant (e.g., alert when < 5 units)
- [ ] Alert triggered when product hits threshold: in-app notification
- [ ] Product auto-marked unavailable when stock = 0 (hidden from AI extraction catalog context)
- [ ] AI restock timing: "Based on current sales velocity, this variant will sell out in ~8 days" (shown when ≥ 4 weeks data available)
- [ ] Manual stock adjustment with reason field (received new stock, returns, corrections)

---

### M-15 · Offers & Promotions
`Sprint 9` | `Priority: P2` | `Story Points: 8`

#### 🔴 BLOCKS ON
- **M-14** — Products must exist.

#### ✅ Acceptance Criteria
- [ ] Create offer types: percentage discount, fixed amount off, bundle (buy X get Y)
- [ ] Set validity period: start datetime, end datetime — offer auto-activates and auto-deactivates
- [ ] Apply offer scope: specific products, specific categories, or all catalog
- [ ] Active offers applied automatically at order creation if conditions met — discount shown on order total
- [ ] AI suggests products to promote based on: high inventory + low recent sales
- [ ] Offer list shows: active / upcoming / expired with date ranges

---

### M-17 · AI-Prioritized Daily Alerts
`Sprint 9` | `Priority: P2` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **M-16** — Follow-up alerts must exist.
- **AI-10** — Proactive detection must be running.
- **M-13** — Stock alerts must exist.

#### 📋 IMPLEMENTATION NOTES
- Initial ranking model: sort by potential revenue impact (estimated order value × AI-assessed conversion probability). Calibrate from real data, not assumptions.

#### ✅ Acceptance Criteria
- [ ] Daily snapshot compiled: follow-ups due (AI-ranked), orders awaiting confirmation, low-stock alerts, unread urgent messages
- [ ] AI ranks alerts by business impact — not chronological order
- [ ] Each alert links directly to the relevant conversation / order / product
- [ ] Merchant can dismiss individual alerts or mark as done
- [ ] Estimated completion time shown per alert ("~2 min" for reply, "~5 min" for order confirmation)
- [ ] Email digest sent at merchant's configured time (default: 8 AM Cairo time)

---

### M-20 · CSV Import
`Sprint 9` | `Priority: P3` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **M-14** — Product model must exist as import target.

#### 📋 IMPLEMENTATION NOTES
- Arabic text encoding from Excel must be handled: support both UTF-8 and UTF-8 BOM inputs.
- Files > 100 rows must run via SYS-18 background job — never block the HTTP request.

#### ✅ Acceptance Criteria
- [ ] Upload CSV via file picker (max 10 MB)
- [ ] Column mapping UI: match CSV columns to product fields (name, price, size, colour, stock, etc.)
- [ ] Preview first 5 rows before committing import
- [ ] Validation per row: shows errors (missing required fields, invalid price format)
- [ ] Can import valid rows and skip invalid rows (partial import with report)
- [ ] Arabic text from Excel preserved correctly (UTF-8 BOM handled)
- [ ] Files > 100 rows processed via background job with progress indicator
- [ ] Import summary: X rows imported, Y rows skipped (with per-row reasons)

---

### AD-02 · Subscription Management
`Sprint 10` | `Priority: P3` | `Story Points: 8`

#### 🔴 BLOCKS ON
- Payment provider must be selected and integrated (Stripe recommended for international + Egyptian merchants).

#### 📋 IMPLEMENTATION NOTES
- Plan tiers (Free / Pro / Enterprise) and feature access per tier must be defined before implementation — directly drives SYS-07 flag defaults.
- Payment provider selection impacts: integration complexity, Egyptian merchant billing support, and payout timing.

#### ✅ Acceptance Criteria
- [ ] Admin views all merchants with: current plan, billing status, next renewal date
- [ ] Admin can manually upgrade or downgrade any merchant's plan
- [ ] Plan change reflects immediately in SYS-07 feature flags (no wait until next billing cycle)
- [ ] Proration calculated automatically for mid-cycle upgrades
- [ ] Subscription pause: merchant data retained, features disabled, billing stopped
- [ ] Cancellation: merchant data retained 30 days post-cancellation then purged
- [ ] Payment failure webhook: failure → merchant notified → 7-day grace period → plan downgraded

---

### AD-05 · Usage Statistics
`Sprint 10` | `Priority: P3` | `Story Points: 5`

#### 🔴 BLOCKS ON
- **AD-01** — Admin authentication.

#### 📋 IMPLEMENTATION NOTES
- Usage metrics to track must be agreed with the team: messages sent, AI API calls (by type), orders processed, storage used, export count.

#### ✅ Acceptance Criteria
- [ ] Admin view: per-merchant usage for selected period (day / week / month)
- [ ] Shows: messages sent, AI calls made (by type), orders processed, storage used, CSV exports
- [ ] Highlights merchants approaching plan limit (> 80% of any quota)
- [ ] Export usage report as CSV for billing audit
- [ ] Admin alert when any merchant exceeds 90% of plan limit
- [ ] Trend charts: usage over time (weekly for past 12 weeks)

---

---

# Appendix A — Sprint Allocation Summary

| Sprint | Phase | Stories | Key Deliverable |
|--------|-------|---------|----------------|
| **Sprint 0** | 1 | SYS-01, SYS-02, SYS-05, SYS-07, M-01, AD-01 | Database, Auth, DevOps ready |
| **Sprint 1** | 1 | SYS-03 (incl. SignalR), M-02, M-03 | Instagram connected, real-time inbox live |
| **Sprint 2** | 1 | M-07, M-14 | Customers and catalog |
| **Sprint 3** | 1 | M-21, M-10, M-09, M-11, M-08 | Product sharing + full order flow + CSV export |
| **Sprint 4** | 2 | SYS-10, AI-01, AI-11, AI-07 | AI foundation: NLP + safety + confidence |
| **Sprint 5** | 2 | SYS-18, AI-02, AI-06 | Order extraction + reply suggestions |
| **Sprint 6** | 2 | AI-03, AI-04, AI-05, M-04, M-06, M-16, M-19 | CRM intelligence, tagging, alerts |
| **Sprint 7** | 2 | M-05, M-12, M-18, AD-03, AD-04 | Kanban, dashboard, search, admin |
| **Sprint 8** | 3 | AI-08, AI-09, AI-10 | Autonomous AI actions |
| **Sprint 9** | 3 | M-13, M-15, M-17, M-20 | Stock, promotions, daily digest, import |
| **Sprint 10** | 3 | AD-02, AD-05 | Billing and usage metering |

---

# Appendix B — Critical External Dependencies & Lead Times

| Dependency | Owner | Estimated Wait | Action Required |
|------------|-------|---------------|----------------|
| Meta Business Verification | Meta | 3–10 business days | Start Day 1 of Sprint 0 |
| Instagram `instagram_manage_messages` permission | Meta | 1–5 days after verification | Apply immediately after verification |
| OpenAI API key provisioning | Team | 1 day | Create account, add to Secrets Manager before Sprint 4 |
| Payment gateway (Stripe) | Team | 1 day setup | Decide in Sprint 8, set up in Sprint 10 |
| 50-conversation Egyptian Arabic test dataset | Team | Sprint 0–3 (collect during Phase 1) | Begin collecting from real conversations immediately — required before Sprint 4 AI work starts |

---

# Appendix C — Phase Gate Criteria

All gate criteria must be met before moving to the next phase.

### Phase 1 → Phase 2 Gate
- [ ] Merchant can register and connect Instagram account without team assistance
- [ ] Incoming DMs appear in inbox within 2 seconds (real-time inbox via SignalR in SYS-03 working)
- [ ] Merchant can create order, confirm it, and export CSV for external shipping
- [ ] Zero cross-tenant data leaks verified by automated integration test
- [ ] CI/CD pipeline deployed to staging with no manual steps required
- [ ] 50-conversation test dataset collected and human-labelled (required for AI-01 validation in Sprint 4)

### Phase 2 → Phase 3 Gate
- [ ] AI extraction accuracy ≥ 85% F1 on 50-order test set
- [ ] AI-07 safety guardrails blocking all blacklisted patterns in test suite
- [ ] Reply suggestions accepted by merchants ≥ 60% of the time (measured in beta with real users)
- [ ] Background jobs completing without failures for 7 consecutive days
- [ ] OpenAI cost per tenant per month confirmed within target: < $4/month at expected usage volume

### Phase 3 Launch Gate
- [ ] Auto-send tested on 100 orders with zero incorrect confirmations
- [ ] All autonomous actions have full audit logs and merchant can revert any action
- [ ] Subscription billing flow tested end-to-end including payment failure scenarios
- [ ] Load test: platform stable at 500 concurrent merchants

---

# Appendix D — Story Point Summary by Phase

| Phase | System Points | User Story Points | Phase Total |
|-------|---------------|-------------------|-------------|
| Phase 1 (SYS + User) | SYS-01: 13, SYS-02: 8, SYS-03: 13, SYS-05: 5, SYS-07: 5 = **44** | M-01: 8, AD-01: 3, M-02: 5, M-03: 3, M-07: 5, M-14: 8, M-21: 3, M-10: 3, M-09: 5, M-11: 3, M-08: 5 = **51** | **95** |
| Phase 2 (SYS + User) | SYS-10: 8, SYS-18: 8 = **16** | AI-01: 8, AI-11: 5, AI-07: 5, AI-02: 13, AI-06: 8, AI-03: 5, AI-04: 5, AI-05: 3, M-04: 5, M-06: 5, M-16: 5, M-19: 5, M-05: 5, M-12: 8, M-18: 8, AD-03: 3, AD-04: 5 = **107** | **123** |
| Phase 3 (User only) | — | AI-08: 5, AI-09: 3, AI-10: 5, M-13: 8, M-15: 8, M-17: 5, M-20: 5, AD-02: 8, AD-05: 5 = **52** | **52** |
| **Total** | **60** | **210** | **270** |

> A team velocity of ~25–30 points per sprint is assumed for planning. Adjust sprint boundaries during Phase 1 retrospectives.

---

*Document version 2.0 — Tager AI Implementation Plan*
*Sources: tager-ai-implementation-plan.md (v1.0), systemStories.txt, User_Stories.md, DetailsStories.py*
