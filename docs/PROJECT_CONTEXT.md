# TagerAI Project Context

This file summarizes the two primary project references:

- `F:\iti\Graduation Project\TagerAI_Database_Schema.md`
- `F:\iti\Graduation Project\TagerAI_Implementation_Plan.md`

Use those files as the source of truth for full detail. Use this file as the day-to-day implementation compass inside the backend repo.

## Product Direction

TagerAI is a multi-tenant social commerce platform for merchants. The product starts as a manual operational tool, then adds AI assistance, then optional autonomous AI actions.

The delivery model has three phases:

1. Phase 1 - Manual Core Platform
   - Merchant registration and authentication.
   - Instagram connection and real-time inbox.
   - Manual chat, customer profile management, product catalog, order flow, and CSV export.
   - No AI behavior should be required for Phase 1 acceptance.

2. Phase 2 - AI Assistant
   - NLP foundation, confidence scoring, safety guardrails, and background jobs.
   - AI order extraction, reply suggestions, customer insights, auto-tagging, search, Kanban, dashboards, and admin logs/settings.
   - AI proposes actions, but merchant review remains central.

3. Phase 3 - AI Autonomous + Advanced
   - Explicit opt-in autonomous actions only.
   - Auto-confirmation, continuous profile updates, proactive follow-up detection, stock prediction, offers, daily alerts, CSV import, subscriptions, and usage statistics.
   - Default for autonomous features is always off.

## Architecture Baseline

- Backend stack: .NET / ASP.NET Core with EF Core.
- Database: PostgreSQL.
- Multi-tenancy: row-level tenant isolation with `tenant_id` on tenant-scoped tables.
- Query safety: EF Core global query filters should enforce tenant scope and soft delete filters.
- Realtime: ASP.NET Core SignalR at `/hubs/inbox`.
- Instagram integration: Instagram Graph API webhook ingestion and outbound messaging.
- Feature flags: per-tenant `tenant_features` table, evaluated by middleware and cached briefly.
- Background processing: required before Phase 2 AI jobs and Phase 3 autonomous workflows.
- Secrets: environment variables for development; managed secret store for production.
- DevOps: GitHub Actions, PR checks, environment secrets, dev/staging/prod flow.

## Database Principles

- UUID primary keys, typically generated with `gen_random_uuid()`.
- Every table has `created_at` and `updated_at`.
- Selected business-critical tables also have `created_by` and `updated_by`.
- Soft delete uses nullable `deleted_at`; `NULL` means active.
- Orders, messages, relation tables, audit/history rows are not soft-deleted.
- Orders are cancelled through state transitions, never deleted.
- Order items use snapshot fields to preserve product name, variant, size, unit price, and subtotal as they were at order time.
- Tags are split by purpose:
  - `customer_tags` for CRM segmentation.
  - `conversation_tags` for inbox triage.
- Product stock is tracked at `product_variant_size_stocks`.
- Channels are extensible beyond Instagram through a `type` column.
- Access tokens in `channels` must be encrypted at rest.

## Core Tables

Identity and tenancy:

- `tenants`
- `users`
- `tenant_memberships`
- `tenant_features`

Channels and messaging:

- `channels`
- `customers`
- `customer_channels`
- `conversations`
- `messages`
- `attachments`

Tagging:

- `customer_tags`
- `customer_tag_relations`
- `conversation_tags`
- `conversation_tag_relations`

Catalog and inventory:

- `categories`
- `products`
- `product_variants`
- `product_variant_size_stocks`

Orders and operations:

- `orders`
- `order_items`
- `order_status_history`
- `notifications`

## Phase 1 Implementation Order

Sprint 0:

- SYS-01 Multi-tenant database architecture.
- SYS-02 Authentication and authorization.
- SYS-05 CI/CD pipeline and DevOps.
- SYS-07 Feature flag system.
- M-01 Merchant registration.
- AD-01 Admin authentication.

Sprint 1:

- SYS-03 Instagram Graph API integration plus SignalR realtime hub.
- M-02 Unified inbox.
- M-03 Real-time chat.

Sprint 2:

- M-07 Customer profiles.
- M-14 Product catalog.

Sprint 3:

- M-10 Order detail.
- M-09 Order status tracking.
- M-11 Order confirmation.
- M-08 CSV export.

Phase 1 gate:

- Merchant can register and connect Instagram without team assistance.
- Incoming DMs appear in the inbox within 2 seconds.
- Merchant can create an order, confirm it, and export CSV.
- Automated integration tests verify zero cross-tenant data leaks.
- CI/CD deploys to staging with no manual steps.
- 50 labelled conversation examples exist before Phase 2 AI validation.

## Important Story Constraints

- Registration must create `tenant` plus owner user atomically.
- Login returns short-lived access token plus refresh token.
- Refresh tokens rotate on use and can be revoked.
- Password hashing uses bcrypt with at least 12 rounds.
- Instagram webhooks must verify HMAC-SHA256 signatures.
- Webhooks must respond within 5 seconds.
- Local development should include a mock webhook controller.
- SignalR clients join tenant-scoped groups only.
- Redis backplane is required only when production runs multiple backend instances.
- New AI features should be gated by `tenant_features`.
- Autonomous AI actions require explicit merchant opt-in and audit logs.

## Required Index Themes

- Every tenant-scoped table needs an index on `tenant_id`.
- Inbox: `conversations(tenant_id, status, last_message_at DESC)`.
- Chat history: `messages(conversation_id, created_at DESC)`.
- Webhook deduplication: `messages(channel_message_id)`.
- Customer lookup: `customer_channels(tenant_id, channel_type, external_channel_id)`.
- Kanban: `orders(tenant_id, current_state)`.
- Order search: `orders(tenant_id, order_number)`.
- Notifications: `notifications(tenant_id, user_id, is_read)`.
- Feature flags: `tenant_features(tenant_id, feature_key)`.

## Watch List

These points need explicit team decisions before or during implementation:

- Role names differ between docs:
  - Implementation plan uses `Owner`, `SupportAgent`, `SocialMediaManager`.
  - Schema uses `owner`, `agent`, `viewer`, with admin treated separately.
- `tenant_features` is described as an exception to tenant-scoped tables in one sentence, but its definition includes `tenant_id`. Treat it as tenant-scoped.
- The schema is labelled "Operational Core, No AI" but already includes AI-ready fields like `source = 'ai'`, `ai_confidence`, `confirmed_by_ai`, and `changed_by_ai`.
- The plan says minimum AI flags include `ai_reply_suggestions`, `ai_order_extraction`, `ai_auto_confirm`, `kanban_view`; the schema examples include `ai_auto_send`, `ai_profile_building`, `ai_auto_tagging`, `kanban_board`, `csv_export`.
- Users have no direct `tenant_id`; tenant access comes through `tenant_memberships`.
- Admin isolation needs a final model: separate admin flag, admin membership, or distinct role/claim strategy.
- If migrations already exist, do not reshape them casually; prefer additive fixes unless the team agrees to reset the baseline.

## Implementation Bias

When building backend features, prefer:

- Tenant-safe repositories/services by default.
- Explicit transaction boundaries for workflows that create multiple rows.
- Append-only history for order state changes.
- Snapshot data for order line items.
- Feature flag checks before AI or premium behavior.
- Integration tests around tenant isolation, auth, webhook signature validation, and order state transitions.
- Mockable external API boundaries for Instagram, email, AI providers, and payment gateways.

