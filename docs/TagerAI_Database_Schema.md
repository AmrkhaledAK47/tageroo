# TagerAI — Full Database Schema (Operational Core, No AI)

> **Version:** 1.0 — Operational Core (Phase 1)
> **Engine:** PostgreSQL
> **ORM:** EF Core (.NET)
> **Multi-tenancy:** Row-level isolation via `tenant_id` on every table
> **Soft Delete:** `deleted_at TIMESTAMPTZ` nullable — `NULL` means active, a timestamp means deleted
> **Audit Standard:** All tables carry `created_at` + `updated_at`. Tables that need actor tracking also carry `created_by` + `updated_by`.

---

## Audit Standard

Two tiers are applied across the schema, no exceptions.

**Tier 1 — Timestamps only** (`created_at`, `updated_at`)
Applied to every table. Both are `TIMESTAMPTZ NOT NULL DEFAULT now()`. `updated_at` is refreshed by a trigger or EF Core interceptor on every UPDATE.

**Tier 2 — Full audit** (`created_at`, `updated_at`, `created_by`, `updated_by`)
Applied to tables where knowing *who* made the change is a business or compliance requirement.
`created_by` and `updated_by` are `UUID nullable` referencing `users.id`.

Tables with full four-column audit: `tenants`, `tenant_memberships`, `products`, `product_variants`, `orders`, `customer_tags`, `conversation_tags`, `channels`.

Tables with timestamps only: `messages`, `conversations`, `customers`, `notifications`, `customer_tag_relations`, `conversation_tag_relations`, `customer_channels`, `attachments`, `categories`, `product_variant_size_stocks`, `order_items`, `order_status_history`, `tenant_features`.

---

## Soft Delete Standard

Tables that support soft delete carry `deleted_at TIMESTAMPTZ nullable`.
- `NULL` = active record
- A timestamp value = logically deleted at that point in time

The EF Core global query filter is `WHERE deleted_at IS NULL` on all soft-deletable entities.

Tables with soft delete: `customers`, `conversations`, `users`, `products`, `product_variants`, `customer_tags`, `conversation_tags`, `channels`.

Tables without soft delete: `orders` (cancelled via status only), `order_items`, `messages`, all junction/relation tables, all audit/history tables.

---

## Multi-tenancy

Every table (except `users`, `tenant_features`, `platform_settings`) carries `tenant_id UUID NOT NULL` referencing `tenants.id`. The application layer enforces that every query includes a tenant scope. No cross-tenant data leakage is possible when the global query filter is active in EF Core.

---

## Table Definitions

---

### 1. tenants

The root of the entire schema. Every merchant account is a tenant. All other tenant-scoped tables reference this table via `tenant_id`.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| store_name | VARCHAR(255) | NOT NULL | Display name of the merchant store |
| slug | VARCHAR(100) | NOT NULL, UNIQUE | URL-safe identifier for the tenant (e.g. `my-store`) |
| status | VARCHAR(50) | NOT NULL, DEFAULT 'active' | Tenant account status: `active`, `suspended`, `cancelled` |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Timestamp of account creation |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Timestamp of last update |
| created_by | UUID | nullable, FK → users.id | Admin who created this tenant record |
| updated_by | UUID | nullable, FK → users.id | Admin who last updated this tenant record |

**Notes:**
- `slug` is globally unique — no two tenants may share the same slug.
- `status = 'suspended'` blocks all API access for the tenant without deleting data.
- Tenants are never hard-deleted. Cancellation sets `status = 'cancelled'` and data is retained for 90 days.

---

### 2. users

Platform users — both merchant team members and platform admins. Admins have no `tenant_id` and carry `role = 'admin'` in their membership record, or are identified by a separate admin flag. Identity (password hash, OAuth tokens) is stored separately for security separation.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| name | VARCHAR(255) | NOT NULL | Display name |
| email | VARCHAR(255) | NOT NULL, UNIQUE | Login email — globally unique across the platform |
| phone | VARCHAR(50) | nullable | Contact phone |
| identity | JSONB | NOT NULL, DEFAULT '{}' | Authentication data: password hash, 2FA secret, OAuth tokens, refresh tokens. Stored as JSONB to support multiple auth strategies without schema changes |
| deleted_at | TIMESTAMPTZ | nullable | Soft delete timestamp. NULL = active |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Creation timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |

**Notes:**
- Email is globally unique — one email cannot belong to two users even across tenants.
- `identity` JSONB stores: `{ "password_hash": "...", "two_fa_enabled": true, "two_fa_secret": "...", "last_login_at": "..." }`.
- `deleted_at` soft-deletes a user without removing their audit trail from logs and order records.

---

### 3. tenant_memberships

Junction table that connects users to tenants and defines their role within that tenant. A user may belong to multiple tenants (e.g. an agency managing multiple stores).

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | The tenant this membership belongs to |
| user_id | UUID | NOT NULL, FK → users.id | The user who is a member |
| role | VARCHAR(50) | NOT NULL | Role within the tenant: `owner`, `agent`, `viewer` |
| status | VARCHAR(50) | NOT NULL, DEFAULT 'active' | Membership status: `active`, `invited`, `suspended` |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the membership was created |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |
| created_by | UUID | nullable, FK → users.id | Who invited this user |
| updated_by | UUID | nullable, FK → users.id | Who last changed this membership |

**Constraints:**
- UNIQUE(tenant_id, user_id) — a user can only have one membership per tenant.

**Notes:**
- `role = 'owner'` is the primary merchant who registered the account. Only one owner per tenant.
- `role = 'agent'` is a team member who can respond to conversations and manage orders.
- `role = 'viewer'` has read-only access to reports and dashboards.
- `status = 'invited'` means the user has been sent an invitation but has not accepted yet.

---

### 4. tenant_features

Standalone feature flag table for per-tenant feature control. Replaces any boolean columns on the tenants table. Each feature is a separate row, making it easy to add new features without schema migrations.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | The tenant this flag belongs to |
| feature_key | VARCHAR(100) | NOT NULL | Feature identifier: `ai_reply_suggestions`, `ai_order_extraction`, `ai_auto_send`, `ai_profile_building`, `ai_auto_tagging`, `kanban_board`, `csv_export` |
| is_enabled | BOOLEAN | NOT NULL, DEFAULT false | Whether the feature is active for this tenant |
| metadata | JSONB | nullable | Optional configuration for the feature (e.g. token budget, confidence thresholds) |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last time this flag was changed |

**Constraints:**
- UNIQUE(tenant_id, feature_key) — one flag per feature per tenant.

**Notes:**
- Feature flags are checked at the API middleware layer before processing any AI-enabled request.
- `metadata` example for `ai_reply_suggestions`: `{ "monthly_token_budget": 500000, "min_confidence": 0.75 }`.
- Changes to feature flags take effect immediately — no deployment required.
- Default flags are seeded when a tenant is created based on their subscription plan.

---

### 5. channels

Represents an external social channel (e.g. an Instagram Business account) connected to a tenant. Designed to be extensible — the `type` field allows future channels (WhatsApp, Facebook Messenger, TikTok) without schema changes.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | The tenant who connected this channel |
| type | VARCHAR(50) | NOT NULL | Channel type: `instagram`, `whatsapp`, `facebook` |
| external_account_id | VARCHAR(255) | NOT NULL | The platform-specific account ID (e.g. Instagram Business Account ID) |
| display_name | VARCHAR(255) | nullable | Provider account name, such as the Instagram username. APIs fall back to `external_account_id` when absent |
| access_token | TEXT | NOT NULL | OAuth access token for API calls — encrypted at rest |
| refresh_token | TEXT | nullable | OAuth refresh token — only present for channels that support token refresh |
| token_expires_at | TIMESTAMPTZ | nullable | Expiry timestamp of the access token. Used by the token refresh background job to proactively refresh before expiry. Critical for Instagram's token lifecycle management |
| status | VARCHAR(50) | NOT NULL, DEFAULT 'connected' | Connection status: `connected`, `disconnected`, `error`, `expired` |
| deleted_at | TIMESTAMPTZ | nullable | Soft delete. NULL = active channel |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the channel was connected |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |
| created_by | UUID | nullable, FK → users.id | User who connected the channel |
| updated_by | UUID | nullable, FK → users.id | User who last updated the channel |

**Constraints:**
- Partial UNIQUE(type, external_account_id) WHERE deleted_at IS NULL — an active provider account can belong to only one tenant globally.

**Notes:**
- `token_expires_at` is populated for Instagram (tokens typically expire after 60 days). A background job checks daily for tokens expiring within 7 days and initiates a refresh.
- `status = 'expired'` is set automatically when a refresh attempt fails. The merchant is notified to reconnect.
- Access tokens and refresh tokens are AES-256 encrypted before storage.
- A tenant may connect multiple accounts of the same provider type. `display_name` is synchronized idempotently from provider metadata; failures retain the external-ID display fallback and retry later.

---

### 6. customers

Represents a customer of a tenant — always discovered automatically from incoming social messages, never created manually by the merchant.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | The tenant this customer belongs to |
| name | VARCHAR(255) | nullable | Customer display name (from social profile or merchant-added) |
| phone | VARCHAR(50) | nullable | Customer phone number |
| email | VARCHAR(255) | nullable | Customer email address |
| address | TEXT | nullable | Delivery address (free text) |
| city | VARCHAR(100) | nullable | City — stored as a separate column for filtering and reporting, not embedded in address text |
| notes | TEXT | nullable | Free-form merchant notes about this customer |
| total_orders | INTEGER | NOT NULL, DEFAULT 0 | Denormalized order count — incremented on order confirmation for fast CRM panel rendering |
| last_active_at | TIMESTAMPTZ | nullable | Timestamp of the customer's most recent message — used for At-Risk detection |
| deleted_at | TIMESTAMPTZ | nullable | Soft delete. NULL = active customer |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the customer record was first created |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |

**Constraints:**
- UNIQUE(tenant_id, phone) — composite unique constraint. A phone number must be unique within a tenant but two different tenants can have the same phone number as a customer.
- Column-level UNIQUE on phone alone is intentionally removed.

**Notes:**
- `total_orders` is a denormalized counter updated on every order state transition to `confirmed`. It avoids an expensive COUNT query on every CRM panel render.
- `last_active_at` is updated on every incoming message from this customer.
- `city` is kept separate from `address` to allow filtering (e.g. "show all customers in Cairo") without string parsing.
- Customer records are tenant-scoped. The same real person interacting with two different stores creates two separate customer records.

---

### 7. customer_channels

Links a customer to their identity on a specific social channel. A customer may have a presence on multiple channels (Instagram DM, Facebook comment, etc.) and this table stores each channel identity separately.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| customer_id | UUID | NOT NULL, FK → customers.id | The customer this channel identity belongs to |
| channel_type | VARCHAR(50) | NOT NULL | The channel: `instagram`, `whatsapp`, `facebook` |
| external_channel_id | VARCHAR(255) | NOT NULL | The customer's ID on that platform (e.g. Instagram user ID) |
| username | VARCHAR(255) | nullable | The customer's handle or username on that platform (e.g. `@john_doe`) |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When this channel identity was first seen |

**Constraints:**
- UNIQUE(tenant_id, channel_type, external_channel_id) — one record per customer per channel per tenant.

**Notes:**
- When a webhook arrives with an `external_channel_id`, the system looks up this table to find the matching customer record.
- If no match is found, a new `customer` and a new `customer_channel` row are created automatically in the same transaction.

---

### 8. customer_tags

Tag definitions that merchants create to label and segment their customers. Each tag belongs to one tenant.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| name | VARCHAR(100) | NOT NULL | Tag label (e.g. `VIP`, `Price Sensitive`, `Loyal Buyer`) |
| color | VARCHAR(7) | NOT NULL | Hex color code for UI display (e.g. `#FF5733`) |
| deleted_at | TIMESTAMPTZ | nullable | Soft delete. NULL = active tag |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Creation timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |
| created_by | UUID | nullable, FK → users.id | User who created this tag |
| updated_by | UUID | nullable, FK → users.id | User who last updated this tag |

**Constraints:**
- UNIQUE(tenant_id, name) — tag names must be unique within a tenant.

---

### 9. customer_tag_relations

Junction table linking customers to their applied tags. Supports both manual tagging by a merchant and automated AI tagging.

| Column | Type | Constraints | Description |
|---|---|---|---|
| customer_id | UUID | NOT NULL, FK → customers.id | The tagged customer |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| tag_id | UUID | NOT NULL, FK → customer_tags.id | The applied tag |
| source | VARCHAR(50) | NOT NULL, DEFAULT 'manual' | Who applied the tag: `manual` (merchant) or `ai` (automated) |
| ai_confidence | DECIMAL(4,3) | nullable | Confidence score (0.000–1.000) when `source = 'ai'`. NULL for manual tags |
| applied_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the tag was applied |

**Constraints:**
- PK(customer_id, tag_id) — a customer cannot have the same tag twice.

**Notes:**
- `source` and `ai_confidence` were added to track the origin of each tag for auditing and AI quality monitoring.
- Merchants can override AI-applied tags at any time.
- When an AI tag is removed by a merchant, the record is deleted (no soft delete on junction tables).

---

### 10. conversation_tags

Tag definitions specifically for labelling conversations. Separate from `customer_tags` because conversation labels serve a different purpose — inbox triage — versus customer segmentation.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| name | VARCHAR(100) | NOT NULL | Tag label (e.g. `Urgent`, `Follow Up`, `Payment Pending`) |
| color | VARCHAR(7) | NOT NULL | Hex color code for UI display |
| deleted_at | TIMESTAMPTZ | nullable | Soft delete. NULL = active tag |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Creation timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |
| created_by | UUID | nullable, FK → users.id | User who created this tag |
| updated_by | UUID | nullable, FK → users.id | User who last updated this tag |

**Constraints:**
- UNIQUE(tenant_id, name) — tag names must be unique within a tenant.

---

### 11. conversation_tag_relations

Junction table linking conversations to their applied tags.

| Column | Type | Constraints | Description |
|---|---|---|---|
| conversation_id | UUID | NOT NULL, FK → conversations.id | The tagged conversation |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| tag_id | UUID | NOT NULL, FK → conversation_tags.id | The applied tag |
| source | VARCHAR(50) | NOT NULL, DEFAULT 'manual' | Who applied the tag: `manual` or `ai` |
| ai_confidence | DECIMAL(4,3) | nullable | Confidence score when `source = 'ai'`. NULL for manual |
| applied_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the tag was applied |

**Constraints:**
- PK(conversation_id, tag_id) — a conversation cannot have the same tag twice.

---

### 12. conversations

Represents a messaging thread between a customer and a tenant on a specific channel. Created automatically when the first message arrives from a customer on a connected channel.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| customer_id | UUID | NOT NULL, FK → customers.id | The customer in this conversation |
| channel_id | UUID | NOT NULL, FK → channels.id | The channel this conversation is on |
| channel_type | VARCHAR(50) | NOT NULL | Denormalized channel type for inbox query performance. Avoids joining `channels` on every inbox list render |
| instagram_thread_id | VARCHAR(255) | nullable | The Instagram-specific thread identifier. Nullable to support future non-Instagram channels |
| customer_name | VARCHAR(255) | nullable | Denormalized customer name for inbox list performance. Avoids joining `customers` on every render |
| customer_channel_handle | VARCHAR(255) | nullable | Denormalized customer handle (e.g. `@username`) for inbox display. Avoids joining `customer_channels` |
| unread_count | INTEGER | NOT NULL, DEFAULT 0 | Count of unread messages — decremented to 0 when merchant opens the conversation |
| last_message_preview | TEXT | nullable | Truncated preview of the last message — stored directly for inbox list rendering without fetching messages |
| last_message_at | TIMESTAMPTZ | nullable | Timestamp of the most recent message — used for inbox sorting |
| status | VARCHAR(50) | NOT NULL, DEFAULT 'open' | Conversation state: `open`, `resolved`, `snoozed` |
| assigned_to | UUID | nullable, FK → users.id | The agent currently handling this conversation. NULL means unassigned |
| deleted_at | TIMESTAMPTZ | nullable | Soft delete. NULL = active conversation |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the conversation was created (i.e. first message received) |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |

**Notes:**
- `channel_type`, `customer_name`, and `customer_channel_handle` are intentional denormalizations. The inbox list query runs on every page load and must be fast. These three fields eliminate three joins on the hottest query in the system.
- `customer_name` and `customer_channel_handle` are updated in the background if the customer record changes — a rare event.
- `unread_count` is incremented by the webhook handler on every incoming message and reset to 0 when the merchant opens the conversation thread.
- `last_message_preview` is truncated to 150 characters before storage.
- `instagram_thread_id` is nullable to keep the schema extensible for future channels.

---

### 13. messages

Every individual message in a conversation — both incoming (from customers) and outgoing (from merchants or AI). The highest-frequency write table in the system.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| conversation_id | UUID | NOT NULL, FK → conversations.id | The conversation this message belongs to |
| channel_message_id | VARCHAR(255) | nullable | The platform-specific message ID from Instagram or other channel (for deduplication) |
| sender_type | VARCHAR(50) | NOT NULL | Who sent the message: `customer`, `agent`, `ai` |
| sender_id | UUID | nullable, FK → users.id | The agent's user ID. Populated only when `sender_type = 'agent'`. NULL for customer and AI messages |
| content | TEXT | NOT NULL | The message text content |
| content_type | VARCHAR(50) | NOT NULL, DEFAULT 'text' | Content format: `text`, `image`, `video`, `audio`, `document`, `sticker` |
| ai_generated | BOOLEAN | NOT NULL, DEFAULT false | True if this message was generated or suggested by AI |
| delivery_status | VARCHAR(50) | NOT NULL, DEFAULT 'pending' | Message delivery lifecycle: `pending`, `sent`, `delivered`, `read`, `failed` |
| metadata | JSONB | nullable | Flexible field for channel-specific data (e.g. Instagram reaction, story reply context, quick reply payload) |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the message was created |

**Notes:**
- `channel_message_id` is used for webhook deduplication — Instagram may deliver the same webhook event more than once. If a message with the same `channel_message_id` and `conversation_id` already exists, the duplicate is discarded.
- `sender_id` is intentionally nullable. Knowing *who* sent it is fully covered by `sender_type`. `sender_id` is only needed for agent attribution in reports.
- `delivery_status` is updated by outgoing webhook callbacks from the channel. For incoming customer messages, it is immediately set to `delivered`.
- Messages are never soft-deleted and never hard-deleted. They are the permanent historical record.

---

### 14. attachments

Media and file attachments associated with messages. Stored separately from `messages` to keep the messages table lean and because not every message has an attachment.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| message_id | UUID | NOT NULL, FK → messages.id | The message this attachment belongs to |
| type | VARCHAR(50) | NOT NULL | Attachment category: `image`, `video`, `audio`, `document`, `sticker` |
| url | TEXT | NOT NULL | Public or signed URL to the stored file |
| mime_type | VARCHAR(100) | nullable | MIME type (e.g. `image/jpeg`, `video/mp4`) |
| file_size | INTEGER | nullable | File size in bytes |
| metadata | JSONB | nullable | Additional data such as image dimensions, video duration, thumbnail URL |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Upload timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |

---

### 14a. message_product_attachments (M-21)

Immutable product-card snapshots stored with an outbound logical message. Catalog edits and soft deletion never rewrite conversation history.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL | Snapshot ID |
| tenant_id | UUID | NOT NULL | Tenant boundary |
| message_id | UUID | NOT NULL, FK to messages.id, CASCADE | Owning logical message |
| product_id | UUID | NOT NULL, FK to products.id, RESTRICT | Source product identity |
| product_name | VARCHAR(255) | NOT NULL | Name captured at send time |
| price | DECIMAL(10,2) | NOT NULL | Base price captured at send time |
| currency_code | CHAR(3) | NOT NULL | MVP value `EGP` |
| image_url | TEXT | NOT NULL | Public HTTPS image captured at send time |
| product_url | TEXT | NOT NULL | Public storefront deep link |
| sort_order | INTEGER | NOT NULL | Carousel order, zero-based |
| created_at / updated_at | TIMESTAMPTZ | NOT NULL | Audit timestamps |

Unique constraint: `(tenant_id, message_id, sort_order)`. Index: `(tenant_id, product_id)`.

### 14b. message_dispatches (M-21)

One row per provider delivery that belongs to a logical message. Mixed text/product messages have `text` and `product_carousel` rows.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL | Delivery-part ID |
| tenant_id | UUID | NOT NULL | Tenant boundary |
| message_id | UUID | NOT NULL, FK to messages.id, CASCADE | Owning logical message |
| kind | VARCHAR(50) | NOT NULL | `text` or `product_carousel` |
| provider_message_id | VARCHAR(255) | nullable | Provider receipt correlation ID |
| status | VARCHAR(50) | NOT NULL, DEFAULT `pending` | Part lifecycle |
| attempt_count | INTEGER | NOT NULL | Provider attempts |
| last_error | TEXT | nullable | Sanitized failure only |
| created_at / updated_at | TIMESTAMPTZ | NOT NULL | Audit timestamps |

Unique constraint: `(tenant_id, message_id, kind)`. The filtered `(tenant_id, provider_message_id)` index is non-unique because providers may reuse identifiers across accounts; strict channel isolation is enforced through the owning message's conversation.

---

### 15. categories

Product categories for organizing the merchant's catalog. Flat list (no nested categories in MVP).

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| name | VARCHAR(100) | NOT NULL | Category name (e.g. `Dresses`, `Accessories`) |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Creation timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |

**Constraints:**
- UNIQUE(tenant_id, name) — category names must be unique within a tenant.

---

### 16. products

Top-level product definition. A product is the parent entity — it holds identity, description, and category. Actual pricing, stock, and variants live in `product_variants`.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| category_id | UUID | nullable, FK → categories.id | Optional category assignment |
| name | VARCHAR(255) | NOT NULL | Product name |
| description | TEXT | nullable | Full product description — used for AI RAG embedding in Phase 2 |
| base_price | DECIMAL(10,2) | NOT NULL | Base display price in local currency. Variant prices may override this |
| status | VARCHAR(50) | NOT NULL, DEFAULT 'active' | Product availability: `active`, `inactive`, `draft` |
| deleted_at | TIMESTAMPTZ | nullable | Soft delete. NULL = active product |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Creation timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |
| created_by | UUID | nullable, FK → users.id | User who created this product |
| updated_by | UUID | nullable, FK → users.id | User who last updated this product |

**Notes:**
- Products are soft-deleted, not hard-deleted. Hard deletion would break `order_items` which reference variants and must retain historical snapshots.
- `status = 'inactive'` hides the product from AI suggestions and the in-chat product picker without deleting it.

---

### 17. product_variants

A variant is a specific sellable configuration of a product — for example, a dress in a specific color. Each variant has its own price, SKU, images, and can have multiple sizes each with their own stock level.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| product_id | UUID | NOT NULL, FK → products.id | The parent product |
| sku | VARCHAR(100) | nullable | Stock-keeping unit identifier |
| color | VARCHAR(100) | nullable | Color label (e.g. `Red`, `Navy Blue`) |
| description | TEXT | nullable | Variant-specific description override |
| price | DECIMAL(10,2) | NOT NULL | Selling price for this variant — overrides the product base_price |
| status | VARCHAR(50) | NOT NULL, DEFAULT 'active' | Variant availability: `active`, `inactive` |
| low_stock_threshold | INTEGER | NOT NULL, DEFAULT 5 | Alert is triggered when any size stock drops to or below this value |
| images | JSONB | NOT NULL, DEFAULT '[]' | Array of image objects: `[{"url":"...","is_primary":true,"sort_order":0}]`. Supports multiple images per variant with one designated primary |
| deleted_at | TIMESTAMPTZ | nullable | Soft delete. NULL = active variant |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Creation timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |
| created_by | UUID | nullable, FK → users.id | User who created this variant |
| updated_by | UUID | nullable, FK → users.id | User who last updated this variant |

**Notes:**
- `images` replaces a separate `image_url` column. The JSONB array supports multiple images, primary image designation, and display ordering without additional tables.
- `low_stock_threshold` is per-variant because a merchant may have different urgency thresholds for different items.

---

### 18. product_variant_size_stocks

Tracks stock levels for each size of a product variant. This is the lowest level of inventory — the exact thing a customer orders.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| product_variant_id | UUID | NOT NULL, FK → product_variants.id | The variant this size belongs to |
| size_label | VARCHAR(50) | NOT NULL | Size designation (e.g. `S`, `M`, `L`, `XL`, `42`) |
| stock_quantity | INTEGER | NOT NULL, DEFAULT 0 | Current available stock — decremented on order confirmation |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Creation timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |

**Constraints:**
- UNIQUE(product_variant_id, size_label) — a variant cannot have duplicate size entries.

**Notes:**
- Stock is decremented here when an order transitions to `confirmed`.
- If `stock_quantity` reaches 0, the size is considered out of stock. The application prevents new orders for out-of-stock sizes.
- Low-stock alerts are fired by comparing `stock_quantity <= product_variants.low_stock_threshold`.

---

### 19. orders

Represents a customer purchase. An order can originate from a conversation (social commerce flow) or be created manually by the merchant. Orders are never deleted — they can only be cancelled via the status field.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| customer_id | UUID | NOT NULL, FK → customers.id | The customer who placed the order |
| conversation_id | UUID | nullable, FK → conversations.id | The conversation this order originated from. NULL if created manually |
| order_number | VARCHAR(50) | NOT NULL | Human-readable order reference (e.g. `ORD-2024-001`) |
| current_state | VARCHAR(50) | NOT NULL, DEFAULT 'received' | Current order status: `received`, `confirmed`, `preparing`, `ready`, `shipped`, `cancelled` |
| total_amount | DECIMAL(10,2) | NOT NULL | Total order value in local currency |
| phone | VARCHAR(50) | nullable | Delivery contact phone — captured at order time, may differ from customer profile phone |
| shipping_address | TEXT | nullable | Full delivery address |
| city | VARCHAR(100) | nullable | Delivery city — stored separately for filtering and Kanban grouping |
| special_instructions | TEXT | nullable | Customer or merchant notes about this specific order |
| source_type | VARCHAR(50) | NOT NULL, DEFAULT 'manual' | How the order was created: `manual` (merchant), `ai_extracted` (AI from chat), `customer_initiated` |
| confirmed_by_ai | BOOLEAN | NOT NULL, DEFAULT false | True if AI sent the order confirmation message to the customer |
| assigned_to | UUID | nullable, FK → users.id | The agent responsible for fulfilling this order |
| confirmation_sent | BOOLEAN | NOT NULL, DEFAULT false | Whether an order confirmation has been sent to the customer |
| confirmation_sent_at | TIMESTAMPTZ | nullable | When the confirmation was sent |
| exported_at | TIMESTAMPTZ | nullable | When this order was included in a CSV export. NULL means not yet exported |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the order was created |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |
| created_by | UUID | nullable, FK → users.id | User or process that created the order |
| updated_by | UUID | nullable, FK → users.id | User who last updated the order |

**Constraints:**
- UNIQUE(tenant_id, order_number) — order numbers are unique within a tenant.

**Notes:**
- `conversation_id` is nullable — a merchant can create an order without a backing conversation (e.g. phone order captured in the system).
- `city` is separate from `shipping_address` for the same reason as on customers — enables filtering by city on the Kanban board.
- `exported_at` enables the "export new orders only" filter for CSV exports.
- Orders are never soft-deleted. Cancellation is always done by transitioning `current_state = 'cancelled'` and creating an `order_status_history` entry.

---

### 20. order_items

The individual line items within an order. Uses the snapshot pattern to freeze product information at the time of order creation.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| order_id | UUID | NOT NULL, FK → orders.id | The order this item belongs to |
| product_variant_size_stock_id | UUID | nullable, FK → product_variant_size_stocks.id | Reference to the exact size/stock row for stock decrement logic. Nullable to support orders where stock tracking is disabled |
| product_name | VARCHAR(255) | NOT NULL | Frozen snapshot of the product name at order time |
| variant_label | VARCHAR(255) | nullable | Frozen snapshot of the variant label (e.g. `Red`) at order time |
| size_label | VARCHAR(50) | nullable | Frozen snapshot of the size (e.g. `L`) at order time |
| unit_price | DECIMAL(10,2) | NOT NULL | Frozen price per unit at order time |
| quantity | INTEGER | NOT NULL | Number of units ordered |
| subtotal | DECIMAL(10,2) | NOT NULL | `unit_price × quantity` — computed at order creation and stored |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Creation timestamp |
| updated_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | Last update timestamp |

**Notes:**
- Snapshot columns (`product_name`, `variant_label`, `size_label`, `unit_price`) are the critical pattern here. Product names and prices change over time. Without snapshots, a January order viewed in June could show different product information — a compliance and support nightmare.
- `product_variant_size_stock_id` is nullable to handle cases where the merchant disables size tracking on a variant, or where the specific size record was deleted after the order was placed.
- `subtotal` is stored (not computed on read) for performance and to prevent rounding drift.

---

### 21. order_status_history

Append-only audit log of every status transition an order goes through. Never updated, never deleted.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| order_id | UUID | NOT NULL, FK → orders.id | The order whose status changed |
| from_status | VARCHAR(50) | nullable | The previous status. NULL for the initial status when order is created |
| to_status | VARCHAR(50) | NOT NULL | The new status after this transition |
| changed_by | UUID | nullable, FK → users.id | The user who triggered the change. NULL if changed by system or AI |
| changed_by_ai | BOOLEAN | NOT NULL, DEFAULT false | True if the status change was triggered by an AI action |
| note | TEXT | nullable | Optional reason or note for this status change (e.g. `Customer requested cancellation`) |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When this transition occurred |

**Notes:**
- This table is append-only by convention — no application logic ever updates or deletes rows here.
- `from_status` is NULL for the very first entry (order creation), representing the transition from nothing to the initial state.
- Both `changed_by` and `changed_by_ai` can coexist — an agent can trigger an AI-assisted state change.
- Provides full order lifecycle audit trail for merchant reports and customer support.

---

### 22. notifications

In-app notifications delivered to specific users within a tenant. System-generated based on events like new orders, low stock, or follow-up alerts.

| Column | Type | Constraints | Description |
|---|---|---|---|
| id | UUID | PK, NOT NULL, DEFAULT gen_random_uuid() | Primary key |
| tenant_id | UUID | NOT NULL, FK → tenants.id | Tenant scope |
| user_id | UUID | NOT NULL, FK → users.id | The user this notification is for |
| type | VARCHAR(100) | NOT NULL | Notification category: `new_order`, `low_stock`, `follow_up_needed`, `order_status_change`, `channel_disconnected` |
| title | VARCHAR(255) | NOT NULL | Short notification headline |
| message | TEXT | NOT NULL | Full notification body text |
| entity_type | VARCHAR(50) | nullable | The entity type this notification is about: `order`, `conversation`, `product_variant`, `channel`. Enables deep-linking from the notification to the relevant record |
| entity_id | UUID | nullable | The specific entity ID for deep-linking. Used together with `entity_type` |
| is_read | BOOLEAN | NOT NULL, DEFAULT false | Whether the user has seen this notification |
| created_at | TIMESTAMPTZ | NOT NULL, DEFAULT now() | When the notification was generated |

**Notes:**
- `entity_type` and `entity_id` together form a polymorphic reference. When a user clicks the notification, the frontend routes to the correct page using these two fields.
- Notifications are generated by background jobs and webhook handlers — never by direct user action.
- Old notifications (> 90 days) are purged by a scheduled cleanup job.

---

## Relationship Summary

| Relationship | Cardinality | Participation |
|---|---|---|
| tenants → tenant_features | One-to-many (one row per feature key) | Tenant MUST have features; features MUST belong to tenant |
| tenants → tenant_memberships | One-to-many | Tenant MUST have at least one membership; membership MUST belong to tenant |
| tenants → channels | One-to-many | Tenant MAY have zero channels; channel MUST belong to tenant |
| tenants → customers | One-to-many | Tenant MAY have zero customers; customer MUST belong to tenant |
| tenants → conversations | One-to-many | Tenant MAY have zero conversations; conversation MUST belong to tenant |
| tenants → products | One-to-many | Tenant MAY have zero products; product MUST belong to tenant |
| tenants → orders | One-to-many | Tenant MAY have zero orders; order MUST belong to tenant |
| users → tenant_memberships | One-to-many | User MUST have at least one membership; membership MUST reference a user |
| customers → conversations | One-to-many | Customer MAY have zero conversations; conversation MUST belong to a customer |
| customers → orders | One-to-many | Customer MAY have zero orders; order MUST belong to a customer |
| customers → customer_channels | One-to-many | Customer MUST have at least one channel identity; channel identity MUST belong to a customer |
| customers → customer_tag_relations | One-to-many | Customer MAY have zero tags; relation MUST reference a customer |
| conversations → messages | One-to-many | Conversation MUST have at least one message; message MUST belong to a conversation |
| conversations → conversation_tag_relations | One-to-many | Conversation MAY have zero tags; relation MUST reference a conversation |
| conversations → orders | One-to-many | Conversation MAY generate zero orders; order MAY or MAY NOT have a conversation |
| channels → conversations | One-to-many | Channel MAY have zero conversations; conversation MUST belong to a channel |
| messages → attachments | One-to-many | Message MAY have zero attachments; attachment MUST belong to a message |
| products → product_variants | One-to-many | Product MUST have at least one variant; variant MUST belong to a product |
| product_variants → product_variant_size_stocks | One-to-many | Variant MUST have at least one size/stock; size/stock MUST belong to a variant |
| orders → order_items | One-to-many | Order MUST have at least one item; item MUST belong to an order |
| orders → order_status_history | One-to-many | Order MUST have at least one history entry; entry MUST belong to an order |
| order_items → product_variant_size_stocks | Many-to-one | Size/stock MAY appear in zero or many order items; order item MAY or MAY NOT reference a size/stock |
| customer_tags → customer_tag_relations | One-to-many | Tag MAY be applied to zero customers; relation MUST reference a tag |
| conversation_tags → conversation_tag_relations | One-to-many | Tag MAY be applied to zero conversations; relation MUST reference a tag |
| users → notifications | One-to-many | User MAY have zero notifications; notification MUST target a user |
| users → orders (assigned_to) | One-to-many | User MAY be assigned zero orders; order MAY or MAY NOT be assigned |
| users → conversations (assigned_to) | One-to-many | User MAY be assigned zero conversations; conversation MAY or MAY NOT be assigned |

---

## Index Strategy

The following indexes are required beyond primary keys for query performance:

| Table | Index Columns | Reason |
|---|---|---|
| all tables | (tenant_id) | Base tenant isolation filter |
| conversations | (tenant_id, status, last_message_at DESC) | General Inbox list sort |
| conversations | (tenant_id, channel_id, last_message_at DESC, id DESC) | Account-filtered Inbox pagination |
| conversations | UNIQUE (tenant_id, channel_id, instagram_thread_id) WHERE instagram_thread_id IS NOT NULL AND deleted_at IS NULL | Prevent duplicate active provider threads within one account |
| conversations | (tenant_id, customer_id) | Customer conversation lookup |
| conversations | (tenant_id, assigned_to) | Agent inbox filter |
| messages | (conversation_id, created_at DESC) | Chat history load |
| messages | (tenant_id, conversation_id, channel_message_id) | Webhook deduplication within a conversation |
| messages | (tenant_id, channel_message_id) WHERE channel_message_id IS NOT NULL | Delivery-status lookup; channel isolation is enforced through the conversation join |
| orders | (tenant_id, current_state) | Kanban board filter |
| orders | (tenant_id, customer_id) | Customer order history |
| orders | (tenant_id, order_number) | Order search |
| customers | (tenant_id, phone) | Phone lookup on new order |
| customers | (tenant_id, last_active_at) | At-risk detection query |
| customer_channels | (tenant_id, channel_type, external_channel_id) | Webhook customer lookup |
| product_variant_size_stocks | (product_variant_id) | Variant stock queries |
| notifications | (tenant_id, user_id, is_read) | Notification bell badge |
| order_status_history | (order_id, created_at DESC) | Order timeline load |
| tenant_features | (tenant_id, feature_key) | Feature flag lookup |

---

## Soft Delete Global Filter (EF Core)

```
All soft-deletable entities apply:
WHERE deleted_at IS NULL

Affected entities: Customer, Conversation, User, Product, ProductVariant, CustomerTag, ConversationTag, Channel
```

---

*End of TagerAI Operational Core Database Schema v1.0*
